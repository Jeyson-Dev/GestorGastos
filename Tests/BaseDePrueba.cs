using Domain.Entities;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Tests;

/// <summary>
/// Base en memoria, nueva para cada prueba, con dos usuarios que tienen su propia categoría y
/// su propio método de pago. Usa los repositorios reales de Infrastructure.
/// </summary>
public abstract class BaseDePrueba : IDisposable
{
    protected GestorGastosDbContext Contexto { get; }
    protected GastoRepository Gastos { get; }
    protected CategoriaRepository Categorias { get; }
    protected MetodoPagoRepository MetodosPago { get; }
    protected PresupuestoRepository Presupuestos { get; }

    protected Usuario Ana { get; } = new("Ana", "ana@prueba.com", "hash");
    protected Usuario Luis { get; } = new("Luis", "luis@prueba.com", "hash");
    protected Categoria Comida { get; }
    protected Categoria Transporte { get; }
    protected Categoria CategoriaDeLuis { get; }
    protected MetodoPago Efectivo { get; }
    protected MetodoPago MetodoDeLuis { get; }

    protected BaseDePrueba()
    {
        Contexto = new GestorGastosDbContext(
            new DbContextOptionsBuilder<GestorGastosDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        Contexto.Usuarios.AddRange(Ana, Luis);
        Contexto.SaveChanges();

        Comida = new Categoria("Comida", Ana.Id);
        Transporte = new Categoria("Transporte", Ana.Id);
        CategoriaDeLuis = new Categoria("Viajes", Luis.Id);
        Efectivo = new MetodoPago("Efectivo", Ana.Id);
        MetodoDeLuis = new MetodoPago("Tarjeta", Luis.Id);
        Contexto.Categorias.AddRange(Comida, Transporte, CategoriaDeLuis);
        Contexto.MetodosPago.AddRange(Efectivo, MetodoDeLuis);
        Contexto.SaveChanges();

        Gastos = new GastoRepository(Contexto);
        Categorias = new CategoriaRepository(Contexto);
        MetodosPago = new MetodoPagoRepository(Contexto);
        Presupuestos = new PresupuestoRepository(Contexto);
    }

    protected void RegistrarGasto(decimal monto, DateTime fecha, Categoria? categoria = null)
    {
        Contexto.Gastos.Add(new Gasto(monto, fecha, (categoria ?? Comida).Id, Efectivo.Id, Ana.Id));
        Contexto.SaveChanges();
    }

    public void Dispose()
    {
        Contexto.Dispose();
        GC.SuppressFinalize(this);
    }
}
