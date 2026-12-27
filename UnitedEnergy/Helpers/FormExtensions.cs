using System;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.Mvc.Html;

namespace UnitedEnergy.Helpers
{
    public static class FormExtensions
    {
        /// <summary>One choice in a group, shown as a button. The type is "radio" or "checkbox".</summary>
        public static MvcHtmlString Tick(this HtmlHelper html, string name, string value, string type, bool selected)
        {
            var id = name + "-" + Regex.Replace(value, "[^A-Za-z0-9]", "");
            return MvcHtmlString.Create(
                "<div class=\"choice\"><input type=\"" + type + "\" name=\"" + name + "\" id=\"" + id + "\" value=\"" + html.Encode(value) + "\"" +
                (selected ? " checked" : "") + " /><label for=\"" + id + "\">" + Icons.Icon("check") + " " + html.Encode(value) + "</label></div>");
        }

        /// <summary>An optional drop-down list that starts on "Not sure".</summary>
        public static MvcHtmlString Choose<TModel>(this HtmlHelper<TModel> html, Expression<Func<TModel, string>> property,
            string label, string[] choices)
        {
            return MvcHtmlString.Create(
                "<div class=\"field\"><label for=\"" + html.IdFor(property) + "\">" + html.Encode(label) + "</label>" +
                html.DropDownListFor(property, new SelectList(choices), "Not sure") + "</div>");
        }

        /// <summary>A label, its text box and its error message, linked together for screen readers.</summary>
        public static MvcHtmlString Field<TModel>(this HtmlHelper<TModel> html, Expression<Func<TModel, string>> property,
            string label, object attributes = null, bool optional = false, bool multiline = false)
        {
            var name = ExpressionHelper.GetExpressionText(property);
            var id = html.IdFor(property).ToString();
            var errorId = id + "-error";

            var attrs = HtmlHelper.AnonymousObjectToHtmlAttributes(attributes);
            attrs["aria-describedby"] = errorId;
            if (!html.ViewData.ModelState.IsValidField(name))
            {
                attrs["aria-invalid"] = "true";
            }
            if (!optional)
            {
                attrs["required"] = "required";
            }

            var input = multiline ? html.TextAreaFor(property, attrs) : html.TextBoxFor(property, attrs);
            var note = optional ? " <span class=\"optional\">(optional)</span>" : "";

            return MvcHtmlString.Create(
                "<div class=\"field\"><label for=\"" + id + "\">" + html.Encode(label) + note + "</label>" +
                input +
                html.ValidationMessageFor(property, null, new { id = errorId }) + "</div>");
        }
    }
}
