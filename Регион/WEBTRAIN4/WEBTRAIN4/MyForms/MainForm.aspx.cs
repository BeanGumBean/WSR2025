using DBLib;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.EnterpriseServices;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using WEBTRAIN4.Manager;

namespace WEBTRAIN4.MyForms
{
    public partial class MainForm : System.Web.UI.Page
    {
        private readonly ApiService _apiService;
        private List<Manager.ClassWorker> _worker;
        private List<DBLib.WorkingCalendar> _workcalen;
        private List<DBLib.Event> _events;

        public MainForm()
        {
            _apiService = new ApiService();
        }
        protected async void Page_Load(object sender, EventArgs e)
        {
            BindDate(string.Empty);
            _workcalen = await _apiService.GetWorkingCalendars();
            _events = await _apiService.GetEvents();
            _worker = await _apiService.GetWorkers();
            if (_workcalen == null || _worker == null || _events == null)
            {
                Response.Write("API не подключен");
                return;
            }
        }

        protected void SearchTB_TextChanged(object sender, EventArgs e)
        {
            var search = SearchTB.Text;
            BindDate(search);
        }

        protected async void BtnQR_Click(object sender, EventArgs e)
        {
            System.Web.UI.WebControls.Button btn = (System.Web.UI.WebControls.Button)sender;
            var list = await _apiService.GetWorkers();
            int id = Convert.ToInt32(btn.CommandArgument);
            SelectedWorker.worker = list.FirstOrDefault(p => p.Id == id);
            Response.Redirect("QR-Code.aspx");
        }
 
        protected async void BtnCal_Click(object sender, EventArgs e)
        {
            var listevent = await _apiService.GetEvents();
            System.Web.UI.WebControls.Button btn = sender as System.Web.UI.WebControls.Button;
            DBLib.Event @event = listevent.FirstOrDefault(p => p.Name == btn.CommandArgument);
            string filepath = $"C:\\Users\\Пользователь\\source\\repos\\WEBTRAIN3\\WEBTRAIN3\\bin\\CalendarOf{btn.CommandArgument}.ics";
            using (StreamWriter wt = File.CreateText(filepath))
            {
                wt.WriteLine($"BEGIN:VCALENDAR\n" + $"VERSION:2.0\n" + $"BEGIN:VEVENT\n" + $"SUMMARY:{@event.Name}\n" + $"DTSTART:{@event.DateOfStart}\n" + $"DTEND:{@event.DateOfEnd}\n" + $"DTSTAMP:{@event.DateOfStart}\n" + $"UID:123167{@event.Id}\n" + $"DESCRIPTION:{@event.Description}\n" + $"LOCATION:\n" + $"ORGANIZER:{@event.MainWorker}\n" + $"STATUS:CONFIRMED\n" + $"PRIORITY:0\n" + $"END:VEVENT\n" + $"END:VCALENDAR\n");
            }
        }

        private async void BindDate(string search)
        {
            var listwo = await _apiService.GetWorkers();
            var listevent = await _apiService.GetEvents();
            var listnews = await _apiService.GetNews();

            if (listwo == null || listevent == null || listnews == null)
            {
                Response.Write("API не подключен");
                return;
            }

            NoWorker.Visible = false;
            NoEvents.Visible = false;
            NoNews.Visible = false;

            var filterwor = listwo.FindAll(p => p.FirstName.Contains(search) || p.LastName.Contains(search) || p.MiddleName.Contains(search) || p.Email.Contains(search) || p.Phone.Contains(search) || p.DateOfBirth.Contains(search) || p.Post.Contains(search)).ToList();
            var filterev = listevent.FindAll(p => p.Name.Contains(search) || p.DateOfStart.ToString().Contains(search) || p.MainWorker.Contains(search)).ToList();
            var filtern = listnews.FindAll(p => p.Name.Contains(search) || p.Description.Contains(search) || p.Date.ToString().Contains(search)).ToList();

            if (filterwor.Count == 0)
            {
                NoWorker.Visible = true;
            }
            if (filterev.Count == 0)
            {
                NoEvents.Visible = true;
            }
            if (filtern.Count == 0)
            {
                NoNews.Visible = true;
            }

            LWWorker.DataSource = filterwor;
            LWWorker.DataBind();
            LWEvents.DataSource = filterev;
            LWEvents.DataBind();
            LWNews.DataSource = filtern;
            LWNews.DataBind();
        }

        protected void Calendar_DayRender(object sender, DayRenderEventArgs e)
        {
            if (_worker == null)
            {
                return;
            }

            if (e.Day.Date == DateTime.Today)
            {
                e.Cell.Attributes["style"] = "border: 2px solid lightgreen; border-radius:100%; display: inline-block; width: 30px;";
            }

            if (_workcalen.FirstOrDefault(p => p.ExceptionDate == e.Day.Date && p.IsWorkingDay == false) != null)
            {
                e.Cell.ForeColor = ColorTranslator.FromHtml("Red");
            }

            int countOfEvent = _events.FindAll(p => p.DateOfStart == e.Day.Date).Count;
            if (countOfEvent > 0)
            {
                if (countOfEvent >= 5)
                {
                    e.Cell.Attributes["style"] = "border-radius: 100%; display: inline-block; width: 30px;";
                    e.Cell.BackColor = ColorTranslator.FromHtml("Red");
                }
                if (countOfEvent < 2)
                {
                    e.Cell.Attributes["style"] = "border-radius: 100%; display: inline-block; width: 30px;";
                    e.Cell.BackColor = ColorTranslator.FromHtml("Green");
                }
                else
                {
                    e.Cell.Attributes["style"] = "border-radius: 100%; display: inline-block; width: 30px;";
                    e.Cell.BackColor = ColorTranslator.FromHtml("Yellow");
                }
            }

            int coutnOfBirth = _worker.FindAll(p => p.DateOfBirth == e.Day.Date.ToLongDateString().Remove(e.Day.Date.ToLongDateString().LastIndexOf(' ') - 4, 7)).Count;
            if (coutnOfBirth > 0)
            {
                Literal bicon = new Literal();
                bicon.Text = "<img src = \"Resources\" Width = \"25\" Height = \"25\" />";
                e.Cell.Controls.Add(bicon);
                var birthWorkers = _worker.FindAll(p => p.DateOfBirth == e.Day.Date.ToLongDateString().Remove(e.Day.Date.ToLongDateString().LastIndexOf(' ') - 4, 7));

                e.Cell.ToolTip = String.Join(", ", birthWorkers.Select(p => p.FirstName + ' ' + p.LastName + ' ' + p.MiddleName));
            }
        }
    }
}