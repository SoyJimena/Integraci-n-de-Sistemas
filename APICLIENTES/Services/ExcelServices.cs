using Models.ExcelModel;
using System.Data;
using System.Text;
using ExcelDataReader;
using Models.Clientes;

namespace Services
{
    public class ExcelService
    {
        private readonly string _carpetaExcel;

        public ExcelService()
        {
            _carpetaExcel = @"C:\Users\Jimena\Documents\PanYPaz\BasesDatos";
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public IEnumerable<ExcelModel> LeerArchivosYRelacionar()
        {
            var clientes = new List<ClienteModel>();
            var datosRelacionados = new List<ExcelModel>();

            var archivosExcel = Directory.GetFiles(_carpetaExcel, "*.xlsx");
            Console.WriteLine($"Archivos encontrados: {archivosExcel.Length} archivos.");

            foreach (var archivo in archivosExcel)
            {
                Console.WriteLine($"Procesando archivo: {archivo}");

                using (var stream = File.Open(archivo, FileMode.Open, FileAccess.Read))
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });

                    foreach (DataTable tabla in result.Tables)
                    {
                        Console.WriteLine($"Procesando tabla: {tabla.TableName}");
                        Console.WriteLine("Columnas encontradas: " + string.Join(", ", tabla.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                        if (tabla.Columns.Contains("CRFC") && tabla.Columns.Contains("CRAZONSOCIAL"))
                        {
                            Console.WriteLine("Procesando datos de clientes...");
                            foreach (DataRow row in tabla.Rows)
                            {
                                var rfc = row["CRFC"].ToString();
                                var razonSocial = row["CRAZONSOCIAL"].ToString();

                                if (!string.IsNullOrWhiteSpace(rfc) && !string.IsNullOrWhiteSpace(razonSocial))
                                {
                                    var cliente = new ClienteModel
                                    {
                                        RFC = rfc,
                                        CRAZONSOCIAL = razonSocial,
                                    };

                                    clientes.Add(cliente);
                                }
                            }
                        }

                        if (tabla.Columns.Contains("RFC") && tabla.Columns.Contains("DESCRIPCIÓN"))
                        {
                            Console.WriteLine("Procesando datos de cheques...");
                            foreach (DataRow row in tabla.Rows)
                            {
                                var descripcion = row["DESCRIPCIÓN"].ToString();
                                var rfc = row["RFC"].ToString();
                                var depositoStr = row["DEPÓSITOS"].ToString();
                                var retirosStr = row["RETIROS"].ToString();
                                var fechaStr = row["FECHA"].ToString();

                                if (!string.IsNullOrWhiteSpace(rfc) && !string.IsNullOrWhiteSpace(descripcion))
                                {
                                    decimal monto = 0;
                                    decimal retiros = 0;
                                    DateTime? fecha = null;

                                    if (!string.IsNullOrWhiteSpace(depositoStr) && decimal.TryParse(depositoStr, out var parsedMonto))
                                    {
                                        monto = parsedMonto;
                                    }

                                    if (!string.IsNullOrWhiteSpace(retirosStr) && decimal.TryParse(retirosStr, out var parsedRetiros))
                                    {
                                        retiros = parsedRetiros;
                                    }

                                    if (!string.IsNullOrWhiteSpace(fechaStr))
                                    {
                                        if (double.TryParse(fechaStr, out var fechaNumero))
                                        {
                                            fecha = DateTime.FromOADate(fechaNumero);
                                        }
                                        else if (DateTime.TryParse(fechaStr, out var parsedFecha))
                                        {
                                            fecha = parsedFecha;
                                        }
                                    }

                                    if (string.IsNullOrWhiteSpace(rfc))
                                    {
                                        continue;
                                    }

                                    var cliente = clientes.FirstOrDefault(c => c.RFC == rfc);
                                    if (cliente != null)
                                    {
                                        var cheque = new ExcelModel
                                        {
                                            RFC = cliente.RFC,
                                            CRAZONSOCIAL = cliente.CRAZONSOCIAL,
                                            Descripcion = descripcion,
                                            Deposito = monto,
                                            Retiros = retiros,
                                            Fecha = fecha.HasValue ? DateOnly.FromDateTime(fecha.Value) : default, 
                                        };

                                        datosRelacionados.Add(cheque);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return datosRelacionados;
        }
    }
}

