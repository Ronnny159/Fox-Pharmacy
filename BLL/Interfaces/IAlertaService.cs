using System;
using BLL.DTOs;

namespace BLL.Interfaces;

/// <summary>
/// Contrato para la lógica de negocio relacionada con alertas del sistema.
/// </summary>
public interface IAlertaService
{
    ResultadoOperacion ObtenerLotesProximosAVencer(int diasUmbral = 30);
    ResultadoOperacion ObtenerProductosStockMinimo();
    ResultadoOperacion ObtenerProductosAgotados();
}