using BLL.DTOs;
using BLL.Interfaces;
using DAL.Interfaces;
using Entity;

namespace BLL.Services;

public class AlertaService : IAlertaService
{
    private readonly ILoteDAO _loteDAO;
    private readonly IClienteDAO _clienteDAO;

    private readonly IProductoDAO _productoDAO;  // ← agregar este campo arriba

    public AlertaService(ILoteDAO loteDAO, IClienteDAO clienteDAO, IProductoDAO productoDAO)
    {
        _loteDAO = loteDAO;
        _clienteDAO = clienteDAO;
        _productoDAO = productoDAO;  // ← agregar esta línea
    }




    public ResultadoOperacion ObtenerLotesProximosAVencer(int diasUmbral = 30)
    {
        try
        {
            var hoy = DateTime.Today;
            var lotes = _loteDAO.ObtenerTodosActivos()
                .Where(l => l.Estado == 'A'
                         && l.FechaVencimiento.Date > hoy
                         && (l.FechaVencimiento.Date - hoy).Days <= diasUmbral)
                .OrderBy(l => l.FechaVencimiento)
                .ToList();

            return ResultadoOperacion.Exito($"{lotes.Count} lote(s) próximos a vencer.", lotes);
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }

    public ResultadoOperacion ObtenerProductosStockMinimo()
    {
        try
        {
            var productos = _productoDAO.ObtenerTodos();
            var lotes = _loteDAO.ObtenerTodosActivos();

            var resultado = productos
                .Where(p => {
                    // Sumar SOLO por CantidadActual, ignorar el estado del lote
                    int stock = lotes.Where(l => l.IdProducto == p.IdProducto)
                                     .Sum(l => l.CantidadActual);
                    return stock > 0 && stock <= p.StockMinimo;
                })
                .OrderBy(p => p.Nombre)
                .ToList();

            return ResultadoOperacion.Exito($"{resultado.Count} producto(s) con stock al mínimo.", resultado);
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }

    public ResultadoOperacion ObtenerProductosAgotados()
    {
        try
        {
            var productos = _productoDAO.ObtenerTodos();
            var lotes = _loteDAO.ObtenerTodosActivos();

            var resultado = productos
                .Where(p => {
                    // Stock total real sin importar el estado del lote
                    int stock = lotes.Where(l => l.IdProducto == p.IdProducto)
                                     .Sum(l => l.CantidadActual);
                    return stock == 0;
                })
                .OrderBy(p => p.Nombre)
                .ToList();

            return ResultadoOperacion.Exito($"{resultado.Count} producto(s) agotados.", resultado);
        }
        catch (Exception ex) { return ResultadoOperacion.Fallo(ex); }
    }
}