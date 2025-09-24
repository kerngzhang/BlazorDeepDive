namespace ToDoApp.Models
{
    public class ToDoItem
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        private bool isCompleted;

        public bool IsCompleted
        {
            get { return isCompleted; }
            set 
            { 
                isCompleted = value; 
                if(isCompleted)
                    DateCompleted = DateTime.Now;
            }
        }

        public DateTime DateCompleted { get; set; }
    }
}
