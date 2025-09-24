

namespace ToDoApp.Models
{
    public class ToDoRepository
    {
        private static List<ToDoItem> items = GetModels();

        public static void AddItem(ToDoItem item)
        {
            var maxId = items.Max(c => c.Id);
            item.Id = maxId+1;
            items.Add(item);
        }

        public static List<ToDoItem> GetItems()=>items.OrderBy(c=>c.IsCompleted).ThenByDescending(c=>c.Id).ToList();

        public static List<ToDoItem> GetItemByName(string name)
            =>items.Where(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase)).ToList();

        public static ToDoItem? GetItemById(int id)
        {
            var item = items.FirstOrDefault(c=>c.Id == id);
            if(item is not null)
            {
                return new ToDoItem
                {
                    Id = item.Id,
                    Name = item.Name,
                    IsCompleted = item.IsCompleted,
                    DateCompleted = item.DateCompleted,
                };
            }
            return null;
        }

        public static void UpdateServer(int id  ,ToDoItem item)
        {
            if (id != item.Id) return;
            var itemToUpdate = items.FirstOrDefault(c=>c.Id == id);
            if (itemToUpdate is not null)
            {
                itemToUpdate.IsCompleted = item.IsCompleted;
                itemToUpdate.Name = item.Name;
                itemToUpdate.DateCompleted = item.DateCompleted;
            }
        }

        public static void DeleteItem(int id  )
        {
            var item = items.FirstOrDefault(c=>c.Id==id);
            if(item is not null)
            {
                items.Remove(item);
            }
        }

        public static List<ToDoItem> SearchItems(string filter)
        {
            return items.Where(c => c.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        private static List<ToDoItem> GetModels()
        {
            var result = new List<ToDoItem>();
            for (int i = 0; i < 5; i++)
            {
                result.Add(new ToDoItem
                {
                    Id = i + 1,
                    Name = $"Item {i + 1}",
                });
            }
            return result;
        }
    }
}
