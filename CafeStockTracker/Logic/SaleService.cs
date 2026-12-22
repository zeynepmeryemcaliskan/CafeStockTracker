using System;
using System.Collections.Generic;
using System.Linq;
using CafeStockTracker.Data;
using CafeStockTracker.Models;

namespace CafeStockTracker.Logic
{
    /// <summary>
    /// The delegate = the SHAPE of a method that may listen to the event.
    /// Any method "void X(object sender, RawMaterial material)" can subscribe.
    /// </summary>
    public delegate void CriticalStockHandler(object sender, RawMaterial material);

    /// <summary>
    /// Business rules of selling. The form only collects the cart and listens;
    /// validation, saving and the critical-stock check live here (separation of concerns).
    /// </summary>
    public class SaleService
    {
        /// <summary>
        /// Raised for every consumed raw material that is at or below its critical level
        /// after a sale. The sales screen subscribes and shows a warning.
        /// The service does not know (or care) who listens — that is the point of an event.
        /// </summary>
        public event CriticalStockHandler CriticalStock;

        /// <summary>Completes the sale. Returns the new receipt number.</summary>
        public int CompleteSale(IList<SaleLine> cart, Staff staff)
        {
            if (staff == null || !staff.CanSell)
                throw new UnauthorizedAccessException("This user is not allowed to sell.");
            if (cart == null || cart.Count == 0)
                throw new ArgumentException("The cart is empty.");
            if (cart.Any(d => d.Quantity <= 0))
                throw new ArgumentException("Quantity must be greater than zero.");

            var sale = new Sale { StaffId = staff.Id, Date = DateTime.Now };
            sale.Lines.AddRange(cart);

            var (saleId, materialIds) = SaleRepo.Save(sale);
            Logger.Info($"Sale #{saleId} completed: {sale.Total:0.00} TL, {staff.Username}");

            // after the commit: check only the raw materials this sale touched
            foreach (RawMaterial h in RawMaterialRepo.GetAll())
            {
                if (materialIds.Contains(h.Id) && h.IsCritical)
                    OnCriticalStock(h);
            }
            return saleId;
        }

        /// <summary>Standard pattern: a protected virtual method raises the event.</summary>
        protected virtual void OnCriticalStock(RawMaterial material)
        {
            Logger.Info($"Critical stock: {material.Name} = {material.CurrentAmount:0.##} {material.Unit.Symbol()}");
            CriticalStock?.Invoke(this, material);   // ?. = nobody subscribed -> nothing happens
        }
    }
}
