using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ToDoManager
{//domein
    public class TodoItem
    {
        private bool isCompleted;
        private string title;

        public int Id { get; set; }
        public string Title
        {
            get { return title; }
            set
            {

                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                {
                    throw new ArgumentException("Заглавието е задължително!");
                }//свързано с try catch}
            }
        }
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

        [JsonConstructor]
        public TodoItem(int id, string title, string description, DateTime deadLine, DateTime dueDate, bool isCompleted)
        {
            if (id <= 0)
                throw new ArgumentException(nameof(id), "Id трябва да е положително число.");
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = isCompleted;
        }

        public TodoItem(int id, string title, string description, DateTime deadLine, DateTime dueDate)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException("Id трябва да е положително!");
            }
            if (dueDate.Date < DateTime.Today)
                throw new ArgumentException("Крайната дата не трябва да е в миналото.");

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
