using System;
using System.Collections.Generic;
using System.Text.Json;
using DiarioBienestar.Modelos;
using Microsoft.Maui.Storage;

namespace DiarioBienestar.Repositorio
{
    internal class RegistrosRepository
    {
        private List<RegistroDiario> registros;

        public RegistrosRepository()
        {
            registros = CargarRegistros();
        }

        // GUARDAR
        public void GuardarRegistros()
        {
            var json = JsonSerializer.Serialize(registros);
            Preferences.Set("registrosDiarios", json);

        }

        // AGREGAR
        public bool AgregarRegistro(RegistroDiario registroNuevo)
        {
            registros = CargarRegistros();

            // comprobar si ya existe un registro para la misma fecha
            if (registros.Any(r => r.Fecha.Date == registroNuevo.Fecha.Date))
            {
                return false;
            }

            registros.Add(registroNuevo);
            GuardarRegistros();
            return true;
        }


        // LEER
        public List<RegistroDiario> CargarRegistros()
        {
            if (Preferences.ContainsKey("registrosDiarios"))
            {
                var json = Preferences.Get("registrosDiarios", string.Empty);
                registros = JsonSerializer.Deserialize<List<RegistroDiario>>(json) ?? new List<RegistroDiario>();
            }
            else
            {
                registros = new List<RegistroDiario>();
            }
            return registros;
        }

        // ELIMINAR 
        public void EliminarRegistro(RegistroDiario registroEliminar)
        {
            // buscar por la fecha
            var registroEnLista = registros.FirstOrDefault(x => x.Fecha == registroEliminar.Fecha);

            
            if (registroEnLista != null)
            {
                registros.Remove(registroEnLista);
                GuardarRegistros(); 
            }
        }
    }
}
