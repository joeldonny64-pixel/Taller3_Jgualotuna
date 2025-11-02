using System;
using System.IO;
using System.Threading.Tasks;
using Taller3_Jgualotuna.Models;

namespace Taller3_Jgualotuna.Services
{
    public static class ArchivoService
    {
        public static async Task GuardarAsync(Contacto contacto, double aporteIESS)
        {
            string ruta = Path.Combine(FileSystem.AppDataDirectory, "contactos.txt");

            string contenido =
                $"\n-----------------------------\n" +
                $"Fecha de Registro: {DateTime.Now}\n" +
                $"Tipo Identificación: {contacto.TipoIdentificacion}\n" +
                $"Número: {contacto.Identificacion}\n" +
                $"Nombres: {contacto.Nombres}\n" +
                $"Apellidos: {contacto.Apellidos}\n" +
                $"Correo: {contacto.Correo}\n" +
                $"Salario: {contacto.Salario:C}\n" +
                $"Aporte IESS: {aporteIESS:C}\n";

            await File.AppendAllTextAsync(ruta, contenido);
        }
    }
}
