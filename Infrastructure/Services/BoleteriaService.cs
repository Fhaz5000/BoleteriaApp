using Boleteria.Application.Interfaces.Repositories;
using Boleteria.Application.Interfaces.Services;
using Boleteria.Core.Models;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Boleteria.Infrastructure.Services
{
    public class BoleteriaService : IBoleteriaService
    {
        private readonly IBoletaRepository _boletaRepo;
        private readonly Random _random = new Random();

        public BoleteriaService(IBoletaRepository boletaRepo)
        {
            _boletaRepo = boletaRepo;
        }

        // ==========================================
        // OBTENER BOLETAS POR SORTEO
        // ==========================================
        public async Task<List<Boleta>> ObtenerBoletasPorSorteoAsync(ObjectId sorteoId)
        {
            return await _boletaRepo.ObtenerPorSorteoAsync(sorteoId);
        }

        // ==========================================
        // VALIDAR SI EXISTEN BOLETAS
        // ==========================================
        public async Task<bool> ExistenBoletasAsync(ObjectId sorteoId)
        {
            var existentes = await _boletaRepo.ObtenerPorSorteoAsync(sorteoId);
            return existentes.Any();
        }

        // ==========================================
        // GENERAR BOLETAS
        // ==========================================
        public async Task GenerarBoletasAsync(
         ObjectId sorteoId,
         decimal precio,
         int oportunidadesPorBoleta,
         int cantidadCifras)
        {
            if (cantidadCifras < 1 || cantidadCifras > 4)
                throw new ArgumentException("La cantidad de cifras debe ser entre 1 y 4.");

            if (oportunidadesPorBoleta <= 0)
                throw new ArgumentException("Oportunidades inválidas.");

            // 🔥 Total automático según cifras
            int maxPosibles = (int)Math.Pow(10, cantidadCifras);

            // 🔥 1️⃣ Generar números formateados (0000, 0001...)
            var numeros = Enumerable.Range(0, maxPosibles)
                .Select(n => n.ToString().PadLeft(cantidadCifras, '0'))
                .ToList();

            // 🔥 2️⃣ Mezclar (Fisher-Yates shuffle)
            var random = new Random();

            for (int i = numeros.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (numeros[i], numeros[j]) = (numeros[j], numeros[i]);
            }

            var boletas = new List<Boleta>();
            int index = 0;

            // 🔥 3️⃣ Agrupar en boletas
            while (index < numeros.Count)
            {
                var grupo = numeros
                    .Skip(index)
                    .Take(oportunidadesPorBoleta)
                    .ToList();

                var numerosBoleta = grupo
                    .Select(n => new BoletaNumero
                    {
                        Numero =  n,
                        EsGanador = false
                    })
                    .ToList();

                // 🔥 Si sobra grupo incompleto → marcar el primero como ganador
                if (grupo.Count < oportunidadesPorBoleta)
                {
                    numerosBoleta[0].EsGanador = true;
                }

                boletas.Add(new Boleta
                {
                    SorteoId = sorteoId,
                    Precio = precio,
                    Estado = BoletaEstado.Disponible,
                    FechaCreacion = DateTime.UtcNow,
                    Numeros = numerosBoleta
                });

                index += oportunidadesPorBoleta;
            }

            await _boletaRepo.InsertarMuchosAsync(boletas);
        }



        // ==========================================
        // VENDER BOLETA
        // ==========================================
        public async Task VenderBoletaAsync(ObjectId boletaId)
        {
            var boleta = await _boletaRepo.ObtenerPorIdAsync(boletaId);

            if (boleta == null)
                throw new Exception("Boleta no encontrada.");

            if (boleta.Estado != BoletaEstado.Disponible)
                throw new Exception("La boleta no está disponible.");

            boleta.Estado = BoletaEstado.Vendida;
            boleta.FechaVenta = DateTime.UtcNow;

            await _boletaRepo.ActualizarAsync(boleta);
        }
    }
}
