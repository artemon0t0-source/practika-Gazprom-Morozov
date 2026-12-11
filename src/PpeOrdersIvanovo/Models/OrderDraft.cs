using System;
using System.Collections.Generic;

namespace PpeOrdersIvanovo.Models
{
    internal class OrderDraft
    {
        private readonly List<OrderDraftItem> items = new List<OrderDraftItem>();

        public int ClientId { get; set; }

        public IReadOnlyList<OrderDraftItem> Items
        {
            get { return items.AsReadOnly(); }
        }

        public decimal Total
        {
            get
            {
                decimal total = 0m;

                foreach (OrderDraftItem item in items)
                    total += item.LineTotal;

                return total;
            }
        }

        private OrderDraftItem? FindItem(int productItemId)
        {
            return items.Find(item => item.ProductItemId == productItemId);
        }

        public int GetQuantity(int productItemId)
        {
            OrderDraftItem? item = FindItem(productItemId);
            return item == null ? 0 : item.Quantity;
        }

        private static void ValidateQuantity(long quantity, int availableQuantity)
        {
            if (quantity < 1)
                throw new InvalidOperationException("Количество должно быть целым числом больше нуля.");

            if (availableQuantity <= 0)
                throw new InvalidOperationException("Выбранного размера нет в наличии. Выберите другой размер или товар.");

            if (quantity > availableQuantity)
                throw new InvalidOperationException("Количество с учётом уже добавленных позиций превышает остаток. Доступно: " + availableQuantity + " ед.");
        }

        public void Add(CatalogProduct product, ProductSize size, int quantity)
        {
            if (size.ProductId != product.ProductId)
                throw new InvalidOperationException("Выбранный размер не относится к этой модели.");

            if (quantity < 1)
                throw new InvalidOperationException("Укажите количество больше нуля.");

            OrderDraftItem? item = FindItem(size.ProductItemId);
            long newQuantity = (long)GetQuantity(size.ProductItemId) + quantity;
            ValidateQuantity(newQuantity, size.StockQuantity);

            if (item == null)
            {
                item = new OrderDraftItem();
                item.ProductItemId = size.ProductItemId;
                item.ProductId = product.ProductId;
                items.Add(item);
            }

            item.ProductName = product.ProductName;
            item.Manufacturer = product.Manufacturer;
            item.SizeValue = size.SizeValue;
            item.Quantity = (int)newQuantity;
            item.AvailableQuantity = size.StockQuantity;
            item.UnitPrice = product.FinalPrice;
        }

        public void ChangeQuantity(int productItemId, int quantity)
        {
            OrderDraftItem? item = FindItem(productItemId);

            if (item == null)
                throw new InvalidOperationException("Позиция уже отсутствует в заказе.");

            ValidateQuantity(quantity, item.AvailableQuantity);
            item.Quantity = quantity;
        }

        public void Remove(int productItemId)
        {
            OrderDraftItem? item = FindItem(productItemId);

            if (item != null)
                items.Remove(item);
        }

        public void Refresh(List<CatalogProduct> products, List<ProductSize> sizes)
        {
            foreach (OrderDraftItem item in items)
            {
                CatalogProduct? product = products.Find(model => model.ProductId == item.ProductId);
                ProductSize? size = sizes.Find(position =>
                    position.ProductItemId == item.ProductItemId && position.ProductId == item.ProductId);

                if (product == null || size == null)
                {
                    item.AvailableQuantity = 0;
                    continue;
                }

                item.ProductName = product.ProductName;
                item.Manufacturer = product.Manufacturer;
                item.SizeValue = size.SizeValue;
                item.AvailableQuantity = size.StockQuantity;
                item.UnitPrice = product.FinalPrice;
            }
        }

        public void Clear()
        {
            items.Clear();
            ClientId = 0;
        }
    }
}
