using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPOS_UILayer.Global.Helpers
{
    public static class ValidationHelper
    {
        public static void ShowErrors(
            FluentValidation.Results.ValidationResult result,
            ErrorProvider errorProvider,
            Dictionary<string,Control>ValidationControls)
        {
            errorProvider.Clear();
            foreach (var e in result.Errors)
            { 
                if (!ValidationControls.TryGetValue(
                    e.PropertyName, out Control ctrl))
                    throw new InvalidOperationException("Error while validating control inputs");

                errorProvider.SetError(ctrl,e.ErrorMessage);
            }


        }
    }
}
