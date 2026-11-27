using Autodesk.Revit.DB;
using ElementsNumbering.Extensions;
using MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.Models
{
    public class ElementInRow : ViewModelBase
    {
        private string _newValue;
        private string _currentValue;
        private bool _isNewValueValid;
        private string _errorsReport;

        public Action<ElementInRow> OnNewValueSet;

        public int ElementId { get; set; }
        public string Name { get; set; }

        public bool HasLevel { get; set; }
        public string LevelName { get; set; }
        public double LevelElevation { get; set; }

        public string CurrentValue
        {
            get => _currentValue;
            set
            {
                _currentValue = value;
                OnPropertyChanged(nameof(CurrentValue));
            }
        }

        public string NewValue
        {
            get => _newValue;
            set
            {
                _newValue = value;
                OnPropertyChanged(nameof(NewValue));
                OnNewValueSet?.Invoke(this);
            }
        }

        public bool IsNewValueValid
        {
            get => _isNewValueValid;
            set
            {
                _isNewValueValid = value;
                OnPropertyChanged(nameof(IsNewValueValid));
            }
        }

        public string ErrorsReport
        {
            get => _errorsReport;
            set
            {
                _errorsReport = value;
                OnPropertyChanged(nameof(ErrorsReport));
            }
        }

        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public ElementInRow(Element e)
        {
            ElementId = e.Id.GetIntValue();
            Name = e.Name;
            HasLevel = e.HasLevel(out var lvlName, out var lvlElevation);
            LevelName = lvlName;
            LevelElevation = lvlElevation;

            if (e.TryGetNumber(out var value, out var error))
            {
                CurrentValue = value ?? "";
            }
            else
            {
                CurrentValue = "";
                ErrorsReport = error;
            }

            NewValue = "";
            IsNewValueValid = true;
            ErrorsReport = "";

            XYZ point;

            if (e.Location != null)
            {
                if (e.Location is LocationPoint)
                {
                    point = (e.Location as LocationPoint).Point;
                }
                else
                {
                    point = (e.Location as LocationCurve).Curve.Evaluate(0.5, true);
                }
            }
            else
            {
                point = e.get_BoundingBox(null).Min;
            }

            X = point.X;
            Y = point.Y;
            Z = point.Z;
        }
    }
}