using System;

namespace BusTickets
{
    /// <summary>
    /// Базовый класс предметной области. Содержит общие поля и методы.
    /// </summary>
    public abstract class Entity
    {
        private Guid _id;
        private DateTime _createdAt;

        protected Entity()
        {
            _id = Guid.NewGuid();
            _createdAt = DateTime.Now;
        }

        protected Entity(Guid id, DateTime createdAt)
        {
            _id = id;
            _createdAt = createdAt;
        }

        public Guid Id
        {
            get { return _id; }
            protected set { _id = value; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
            protected set { _createdAt = value; }
        }

        /// <summary>
        /// Краткое описание объекта для вывода в консоль.
        /// </summary>
        public virtual string Describe()
        {
            return string.Format("{0} [{1:g}]", GetType().Name, CreatedAt);
        }

        /// <summary>
        /// Проверка корректности данных. Потомки задают свои правила.
        /// </summary>
        public virtual bool IsValid()
        {
            return Id != Guid.Empty;
        }

        /// <summary>
        /// Печать сведений об объекте.
        /// </summary>
        public void Print()
        {
            Console.WriteLine(Describe());
        }
    }
}
