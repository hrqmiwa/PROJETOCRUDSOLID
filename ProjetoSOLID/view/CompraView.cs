using ProjetoSOLID.model;
using System;

namespace ProjetoSOLID.view
{
    public class CompraView : ICompraView
    {
        public void MostrarCompra(Compra compra)
        {
            Console.WriteLine($"--- COMPRA #{compra.Id} ---");
            Console.WriteLine($"Cliente: {compra.Cliente}");
            Console.WriteLine($"Data: {compra.Data:dd/MM/yyyy HH:mm}");
            Console.WriteLine("Itens:");

            foreach (ItemCompra item in compra.Itens)
            {
                Console.WriteLine(
                    $"  [{item.Produto.Id}] {item.Produto.Nome} - {item.Quantidade} x {item.PrecoUnitario:C2} = {item.Subtotal:C2}");
            }

            Console.WriteLine($"Total: {compra.Total:C2}");
        }
    }
}
