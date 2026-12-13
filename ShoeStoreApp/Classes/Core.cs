using System;
using System.Linq;
using ShoeStoreApp;

namespace ShoeStoreApp
{
    public static class Core
    {
        /// <summary>
        /// Контекст базы данных для доступа к таблицам (сущностям) Entity Framework.
        /// </summary>
        public static ZadanieEntities Context = new ZadanieEntities();

        /// <summary>
        /// Текущий авторизованный пользователь. 
        /// Если равен null, значит в систему вошел гость.
        /// </summary>
        public static Users CurrentUser = null;
    }
}