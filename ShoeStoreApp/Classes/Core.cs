using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoeStoreApp;

namespace ShoeStoreApp.Classes
{
    public static class Core
    {
        public static ZadanieEntities1 Context = new ZadanieEntities1();
        public static Users CurrentUser = null;
    }
}