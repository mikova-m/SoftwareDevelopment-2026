using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoManager
{//domein
    internal class TodoItem
    {
        private bool isCompleted;

        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted
        {
            get
            {
                return isCompleted;
            }
            private set
            {
                isCompleted = value;
            }
        }

        public TodoItem(int id, string title, string description, DateTime deadLine)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException("Id трябва да е положително!");
            }
           
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Заглавието е задължително!");
            }//свързано с try catch
            Id = id;
            Title = title;
            Description = description;// ako napravim if za opisanie se svurzva sus sushtiq try catch!
            DueDate = deadLine;
            IsCompleted = false;
        }

        public void Completed()
        {
            if (IsCompleted)
                throw new InvalidOperationException(
                    "Задачата вече е завършена.");

            isCompleted = true;
        }

        public override string ToString()
        {
            var status = IsCompleted ? "Завършена" : "Незавършена";

            return $"{Id}. {Title} | {Description} | {DueDate:d} | {status}";
        }
    }
}
