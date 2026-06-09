using CLICON.DTOs;
using CLICON.Services;

namespace CLICON;

class Program
{
    private static EurekaBankApiClient _apiClient = new EurekaBankApiClient("http://localhost:5154");

    static async Task Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    BIENVENIDO A EUREKABANK (CLICON)");
        Console.WriteLine("========================================");

        while (true)
        {
            if (_apiClient.CurrentUser == null)
            {
                if (!await MostrarPantallaLogin())
                    break; 
            }
            else
            {
                if (!await MostrarMenuPrincipal())
                    break;
            }
        }
    }

    static async Task<bool> MostrarPantallaLogin()
    {
        Console.WriteLine("\n--- INICIAR SESIÓN ---");
        Console.Write("Usuario: ");
        string? usuario = Console.ReadLine();
        
        Console.Write("Clave: ");
        string? clave = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
        {
            Console.WriteLine("Usuario y clave son requeridos.");
            return true;
        }

        Console.WriteLine("Autenticando...");
        bool success = await _apiClient.LoginAsync(usuario, clave);

        if (success)
        {
            Console.WriteLine($"\n¡Bienvenido, {_apiClient.CurrentUser!.NombreEmpleado ?? _apiClient.CurrentUser.CodigoUsuario}!");
            return true;
        }
        else
        {
            Console.WriteLine("Credenciales inválidas. Intente nuevamente.");
            return true;
        }
    }

    static async Task<bool> MostrarMenuPrincipal()
    {
        Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
        Console.WriteLine("1. Consultar todas las cuentas");
        Console.WriteLine("2. Consultar movimientos de una cuenta");
        Console.WriteLine("3. Registrar un movimiento (Depósito/Retiro)");
        Console.WriteLine("4. Realizar Transferencia");
        Console.WriteLine("5. Cerrar sesión");
        Console.WriteLine("6. Salir");
        Console.Write("Seleccione una opción: ");
        
        string? opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1":
                await ConsultarCuentas();
                break;
            case "2":
                await ConsultarMovimientos();
                break;
            case "3":
                await RegistrarMovimiento();
                break;
            case "4":
                await RealizarTransferencia();
                break;
            case "5":
                _apiClient.Logout();
                Console.WriteLine("Sesión cerrada.");
                break;
            case "6":
                return false; // Exit app
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }

        return true;
    }

    static async Task ConsultarCuentas()
    {
        Console.WriteLine("\nConsultando cuentas...");
        var cuentas = await _apiClient.GetCuentasAsync();

        if (cuentas.Count == 0)
        {
            Console.WriteLine("No se encontraron cuentas.");
            return;
        }

        Console.WriteLine("\nCUENTA   | MONEDA | SALDO     | CLIENTE");
        Console.WriteLine(new string('-', 50));
        foreach (var cuenta in cuentas)
        {
            Console.WriteLine($"{cuenta.CuentaSesion,-8} | {cuenta.Moneda,-6} | {cuenta.Saldo,9:C2} | {cuenta.NombreCliente}");
        }
    }

    static async Task ConsultarMovimientos()
    {
        Console.Write("\nIngrese el número de cuenta: ");
        string? cuenta = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(cuenta))
        {
            Console.WriteLine("Número de cuenta inválido.");
            return;
        }

        Console.WriteLine($"Consultando movimientos de la cuenta {cuenta}...");
        var movimientos = await _apiClient.GetMovimientosAsync(cuenta);

        if (movimientos.Count == 0)
        {
            Console.WriteLine("No se encontraron movimientos para esta cuenta o la cuenta no existe.");
            return;
        }

        Console.WriteLine("\nFECHA       | TIPO | ACCIÓN   | MONTO     | REF");
        Console.WriteLine(new string('-', 55));
        foreach (var mov in movimientos)
        {
            Console.WriteLine($"{mov.Fecha,-10:yyyy-MM-dd} | {mov.TipoMovimientoDescripcion,-4} | {mov.Accion,-8} | {mov.Monto,9:C2} | {mov.CuentaReferencia}");
        }
    }

    static async Task RegistrarMovimiento()
    {
        Console.WriteLine("\n--- REGISTRAR MOVIMIENTO ---");
        
        Console.Write("Cuenta de sesión (8 caracteres): ");
        string? cuentaSesion = Console.ReadLine();

        Console.Write("Tipo de movimiento (Ej: 1=Depósito, 2=Retiro): ");
        if (!int.TryParse(Console.ReadLine(), out int tipoMovimiento))
        {
            Console.WriteLine("Tipo de movimiento inválido.");
            return;
        }

        Console.Write("Monto: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal monto) || monto <= 0)
        {
            Console.WriteLine("Monto inválido.");
            return;
        }

        var request = new MovimientoRequest
        {
            CuentaSesion = cuentaSesion ?? "",
            TipoMovimiento = tipoMovimiento,
            Monto = monto,
            CuentaReferencia = null,
            CodigoEmpleado = _apiClient.CurrentUser!.CodigoEmpleado ?? ""
        };

        Console.WriteLine("Registrando movimiento...");
        var resultado = await _apiClient.RegistrarMovimientoAsync(request);

        Console.WriteLine(resultado.message);
        if (resultado.success && resultado.movimiento != null)
        {
            Console.WriteLine($"Movimiento registrado. Nuevo saldo afectará el Nro de Mov: {resultado.movimiento.Contador}");
        }
    }

    static async Task RealizarTransferencia()
    {
        Console.WriteLine("\n--- REALIZAR TRANSFERENCIA ---");
        
        Console.Write("Cuenta de origen (8 caracteres): ");
        string? cuentaOrigen = Console.ReadLine();

        Console.Write("Cuenta destino (8 caracteres): ");
        string? cuentaDestino = Console.ReadLine();

        Console.Write("Monto a transferir: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal monto) || monto <= 0)
        {
            Console.WriteLine("Monto inválido.");
            return;
        }

        var request = new MovimientoRequest
        {
            CuentaSesion = cuentaOrigen ?? "",
            TipoMovimiento = 9, // 9 = Transferencia SALIDA (la API se encarga del 8)
            Monto = monto,
            CuentaReferencia = cuentaDestino ?? "",
            CodigoEmpleado = _apiClient.CurrentUser!.CodigoEmpleado ?? ""
        };

        Console.WriteLine("Procesando transferencia...");
        var resultado = await _apiClient.RegistrarMovimientoAsync(request);

        Console.WriteLine(resultado.message);
        if (resultado.success && resultado.movimiento != null)
        {
            Console.WriteLine($"Transferencia enviada con éxito. Número de comprobante (Movimiento Origen): {resultado.movimiento.Contador}");
        }
    }
}
