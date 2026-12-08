using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository;
using System.Text;

namespace ERP.PdfTemplates
{
    public class ListPdfTemplate
    {
        public static string CategoryListTemplate(List<Category> categories)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <table class='table table-bordered table-sm table-striped'>
                                <thead>
                                  <tr style='page-break-inside: avoid !important'>
                                    <th class='pl-2 pr-2 text-left'>Code</th>
                                    <th class='pl-2 pr-2 text-left'>Description</th>
                                  </tr>
                             </thead>
                                <tbody>");

            foreach (var category in categories)
            {
                _t.AppendFormat(@"<tr style='page-break-inside: avoid !important'>
                                    <td class='pl-2 pr-2'>{0}</td>
                                    <td class='pl-2 pr-2'>{1}</td>
                                 </tr>", category.Code, category.Description);
            }
            _t.Append(@"</tbody>
                            </table>
                           </body>
                        </html>");

            return _t.ToString();
        }
        public static string CapacityListTemplate(List<Capacity> items)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <table class='table table-bordered table-sm table-striped'>
                                <thead>
                                  <tr style='page-break-inside: avoid !important'>
                                    <th class='pl-2 pr-2 text-left'>Code</th>
                                    <th class='pl-2 pr-2 text-left'>Description</th>
                                  </tr>
                             </thead>
                                <tbody>");

            foreach (var item in items)
            {
                _t.AppendFormat(@"<tr style='page-break-inside: avoid !important'>
                                    <td class='pl-2 pr-2'>{0}</td>
                                    <td class='pl-2 pr-2'>{1}</td>
                                 </tr>", item.Code, item.Description);
            }
            _t.Append(@"</tbody>
                            </table>
                           </body>
                        </html>");

            return _t.ToString();
        }
        public static string CompanyListTemplate(List<Company> items)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <table class='table table-bordered table-sm table-striped'>
                                <thead>
                                  <tr style='page-break-inside: avoid !important'>
                                    <th class='pl-2 pr-2 text-left'>Code</th>
                                    <th class='pl-2 pr-2 text-left'>Description</th>
                                  </tr>
                             </thead>
                                <tbody>");

            foreach (var item in items)
            {
                _t.AppendFormat(@"<tr style='page-break-inside: avoid !important'>
                                    <td class='pl-2 pr-2'>{0}</td>
                                    <td class='pl-2 pr-2'>{1}</td>
                                 </tr>", item.Code, item.Description);
            }
            _t.Append(@"</tbody>
                            </table>
                           </body>
                        </html>");

            return _t.ToString();
        }
        public static string BranchListTemplate(List<BranchVM> branches)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <table class='table table-bordered table-sm table-striped'>
                                <thead>
                                  <tr style='page-break-inside: avoid !important'>
                                    <th class='pl-2 pr-2 text-left'>Code</th>
                                    <th class='pl-2 pr-2 text-left'>Description</th>
                                    <th class='pl-2 pr-2 text-left'>Zone</th>
                                  </tr>
                             </thead>
                                <tbody>");

            foreach (var branch in branches)
            {
                _t.AppendFormat(@"<tr style='page-break-inside: avoid !important'>
                                    <td class='pl-2 pr-2'>{0}</td>
                                    <td class='pl-2 pr-2'>{1}</td>
                                    <td class='pl-2 pr-2'>{2}</td>
                                 </tr>", branch.Code, branch.Description, branch.Zone);
            }
            _t.Append(@"</tbody>
                            </table>
                           </body>
                        </html>");

            return _t.ToString();
        }

        public static string ItemListTemplate(List<Item> Items)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <table class='table table-bordered table-sm table-striped'>
                                <thead>
                                  <tr style='page-break-inside: avoid !important'>
                                    <th class='pl-2 pr-2 text-left'>Code</th>
                                    <th class='pl-2 pr-2 text-left'>Description</th>
                                    <th class='pl-2 pr-2 text-left'>Saleman Rate</th>
                                    <th class='pl-2 pr-2 text-left'>MRP</th>
                                    <th class='pl-2 pr-2 text-left'>Actual Rate</th>
                                  </tr>
                             </thead>
                                <tbody>");

            foreach (var item in Items)
            {
                _t.AppendFormat(@"<tr style='page-break-inside: avoid !important'>
                                    <td class='pl-2 pr-2'>{0}</td>
                                    <td class='pl-2 pr-2'>{1}</td>
                                    <td class='pl-2 pr-2'>{2}</td>
                                    <td class='pl-2 pr-2'>{3}</td>
                                    <td class='pl-2 pr-2'>{4}</td>
                                 </tr>", item.ItemCode, item.ItemDescription, _Converter.ConvertNumberIntoCurrency(item.SalemanRate), _Converter.ConvertNumberIntoCurrency(item.RetailRate), _Converter.ConvertNumberIntoCurrency(item.ActualRate));
            }
            _t.Append(@"</tbody>
                            </table>
                           </body>
                        </html>");

            return _t.ToString();
        }

        public static string ZoneListTemplate(List<Zone> zones)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <table class='table table-bordered table-sm table-striped'>
                                <thead>
                                  <tr style='page-break-inside: avoid !important'>
                                    <th class='pl-2 pr-2 text-left'>Code</th>
                                    <th class='pl-2 pr-2 text-left'>Description</th>
                                  </tr>
                             </thead>
                                <tbody>");

            foreach (var item in zones)
            {
                _t.AppendFormat(@"<tr style='page-break-inside: avoid !important'>
                                    <td class='pl-2 pr-2'>{0}</td>
                                    <td class='pl-2 pr-2'>{1}</td>
                                 </tr>", item.Code, item.Description);
            }
            _t.Append(@"</tbody>
                            </table>
                           </body>
                        </html>");

            return _t.ToString();
        }

        public static string GenericListTemplate(dynamic Items, PdfVM[] arr, string Description)
        {
            var _t = new StringBuilder();
            _t.Append(@"<html>
                          <head>
                          </head>
                          <body>
                            <h6 class='text-center'>" + Description + "</h6>" +
                            "<table class='table table-bordered table-sm table-striped'>" +
                                "<thead>" +
                                    "<tr style='page-break-inside: avoid !important'>");

            for (int i = 0; i < arr.Length; i++)
            {
                _t.AppendFormat(@"      <th class='pl-2 pr-2'>" + arr[i].ColumnName + "</th>");
            }

            _t.Append(@"        </tr>
                                </thead>
                                <tbody>");

            foreach (var item in Items)
            {
                _t.AppendFormat(@"  <tr style='page-break-inside: avoid !important'>");

                for (int i = 0; i < arr.Length; i++)
                {
                    _t.AppendFormat(@"  <td class='pl-2 pr-2 " + arr[i].CSS_Classes + "'>" + item.GetType().GetProperty(arr[i].FieldName).GetValue(item, null) + "</td>");
                }

                _t.Append(@"        </tr>");
            }
            _t.Append(@"        </tbody>
                                <tfoot>
                                    <tr style='page-break-inside: avoid !important'>
                            ");

            for (int i = 0; i < arr.Length; i++)
            {
                _t.AppendFormat(@"      <th class='pl-2 pr-2" + arr[i].CSS_Classes + "'>" + arr[i].Footer + "</th>");
            }

            _t.Append(@"            </tr> 
                                </tfoot>
                            </table>
                           </body>
                        </html>");
            return _t.ToString();
        }
    }
}
