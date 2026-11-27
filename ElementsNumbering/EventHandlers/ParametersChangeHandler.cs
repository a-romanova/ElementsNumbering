using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using ElementsNumbering.Models;
using ElementsNumbering.Revit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.EventHandlers
{
    internal class ParametersChangeHandler : IExternalEventHandler
    {
        private ApplyParametersData _data;
        private BuiltInCategory _category;
        private Action<List<ElementInRow>> _onCompleted;
        private bool _isPending;

        public bool IsPending => _isPending;

        public void SetData(ApplyParametersData data, BuiltInCategory category, Action<List<ElementInRow>> onCompleted)
        {
            _data = data;
            _category = category;
            _onCompleted = onCompleted;
            _isPending = true;
        }

        public void Execute(UIApplication app)
        {
            var data = _data;
            var category = _category;
            var callback = _onCompleted;

            _data = null;
            _category = BuiltInCategory.INVALID;
            _onCompleted = null;
            _isPending = false;

            if (data == null)
                return;

            var written = RevitDataWriter.ApplyParameters(data, category);
            callback?.Invoke(written);
        }

        public string GetName() => "Нумерация элементов";
    }
}