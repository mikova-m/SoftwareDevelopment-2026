using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoManager
{
    internal class ToDoService
    {//Service
        private readonly TodoStorage storage;
        private readonly FileStorage fileStorage;
        public ToDoService(FileStorage file)
        {
            fileStorage = file;
            this.storage = fileStorage.Load();
        }

        public IReadOnlyList<TodoItem> GetAll()
        {
            return storage.Todos;
        }

        public TodoItem FindById(int Id)
        {
            foreach (TodoItem task in storage.Todos)
            {
                if(task.Id == Id) return task;
            }
            return null;
        }

        public void Add(string title, string description, DateTime deadline)
        {
            TodoItem newTask = new TodoItem(storage.NextId, title, description, deadline);
            storage.Todos.Add(newTask);
            storage.NextId++;

            fileStorage.Save(storage);
        }

        public void Completed(int id)
        {
            TodoItem task = FindById(id);

            if(task == null)
            {
                throw new ArgumentException("Няма задача с такова Id.");
            }

            task.Completed();
            fileStorage.Save(storage);
        }

        public void Delete (int id)
        {
            TodoItem todo = FindById(id);

            if (todo == null)
            {
                throw new ArgumentException("Няма задача с такова ID.");
            }

            storage.Todos.Remove(todo);

            fileStorage.Save(storage);
        }
    }
}
