using KafkaLearning.InventoryService.Models;

namespace KafkaLearning.InventoryService.Repositories
{
    //public class InMemoryInventoryRepository : IInventoryRepository
    //{
    //    private readonly List<InventoryItem> _inventory =
    //    [
    //        new InventoryItem
    //    {
    //        ProductId = 500,
    //        ProductName = "Laptop",
    //        AvailableQuantity = 10
    //    },

    //    new InventoryItem
    //    {
    //        ProductId = 501,
    //        ProductName = "Keyboard",
    //        AvailableQuantity = 20
    //    },

    //    new InventoryItem
    //    {
    //        ProductId = 502,
    //        ProductName = "Mouse",
    //        AvailableQuantity = 15
    //    }
    //    ];

    //    public InventoryItem? GetByProductId(int productId)
    //    {
    //        return _inventory
    //            .FirstOrDefault(x => x.ProductId == productId);
    //    }

    //    public bool ReduceStock(int productId, int quantity)
    //    {
    //        var item = GetByProductId(productId);

    //        if (item == null)
    //        {
    //            return false;
    //        }

    //        if (item.AvailableQuantity < quantity)
    //        {
    //            return false;
    //        }

    //        item.AvailableQuantity -= quantity;

    //        return true;
    //    }
    //}
}