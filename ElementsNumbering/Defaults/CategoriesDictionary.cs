using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace ElementsNumbering.Models
{
    internal static class CategoriesDictionary
    {
        public static Dictionary<BuiltInCategory, string> Categories { get; }

        public static Dictionary<BuiltInCategory, BuiltInParameter> ParametersMapping { get; }
        //public static Dictionary<BuiltInCategory, string> ParametersMapping { get; }

        static CategoriesDictionary()
        {
            Categories = new Dictionary<BuiltInCategory, string>
            {
                {BuiltInCategory.INVALID, "Не выбрана"},
                {BuiltInCategory.OST_Rooms, "Помещения" },
                {BuiltInCategory.OST_Doors, "Двери" },
                {BuiltInCategory.OST_Windows, "Окна" },
                {BuiltInCategory.OST_Walls, "Стены" },
            };

            ParametersMapping = new Dictionary<BuiltInCategory, BuiltInParameter>
            {
                {BuiltInCategory.INVALID, BuiltInParameter.INVALID},
                {BuiltInCategory.OST_Rooms, BuiltInParameter.ROOM_NUMBER },
                {BuiltInCategory.OST_Doors, BuiltInParameter.DOOR_NUMBER },
                {BuiltInCategory.OST_Windows, BuiltInParameter.DOOR_NUMBER },
                {BuiltInCategory.OST_Walls, BuiltInParameter.DOOR_NUMBER },
            };

            //ParametersMapping = new Dictionary<BuiltInCategory, string>
            //{
            //    {BuiltInCategory.INVALID, ""},
            //    {BuiltInCategory.OST_Rooms, "Номер" },
            //    {BuiltInCategory.OST_Doors, "Mark" },
            //    {BuiltInCategory.OST_Windows, "Mark" },
            //    {BuiltInCategory.OST_Walls, "Mark" },
            //};
        }
    }
}