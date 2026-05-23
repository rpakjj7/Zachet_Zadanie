using System.ComponentModel;

namespace Zachet_23._05._26.Classes
{
    /// <summary>
    /// Класс для отображения заметок
    /// </summary>
    public class NoteClass
    {
        /// <summary>
        /// Имя заметки
        /// </summary>
        [DisplayName("Название")]
        public string Name { get; set; }

        /// <summary>
        /// Дата и время напоминания
        /// </summary>
        [DisplayName("Дата")]
        public DateTime Data { get; set; }
        /// <summary>
        /// Приоритет заметки
        /// </summary>
        [DisplayName("Приоритет")]
        public Status Priority { get; set; }

        /// <summary>
        /// Статус выполнения
        /// </summary>
        [DisplayName("Статус")]
        public Priority Status { get; set; }
    }
}