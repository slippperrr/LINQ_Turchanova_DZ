namespace Zadanie_2
{
    public partial class Form1 : Form
    {
        List<Department> departments;
        List<Employ> employs;
        public Form1()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            departments = new List<Department>()
            {
                new Department { Name = "Отдел закупок", Reg = "Германия" },
                new Department { Name = "Отдел продаж", Reg = "Испания" },
                new Department { Name = "Отдел маркетинга", Reg = "Испания" }
            };

            employs = new List<Employ>()
            {
                new Employ { Name = "Турчанова", Department = "Отдел закупок" },
                new Employ { Name = "Шитова", Department = "Отдел закупок" },
                new Employ { Name = "Новоселова", Department = "Отдел продаж" },
                new Employ { Name = "Пятачкова", Department = "Отдел продаж" },
                new Employ { Name = "Козлова", Department = "Отдел маркетинга" },
                new Employ { Name = "Первушина", Department = "Отдел продаж" }
            };
        }
        private void button1_Click(object sender, EventArgs e)
        {
            lstResult.Items.Clear();
            var groupedResult = employs
                .Join(departments,
                    emp => emp.Department,
                    dep => dep.Name,
                    (emp, dep) => new { emp, dep })
                .GroupBy(x => x.emp.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Region = g.Select(x => x.dep.Reg).FirstOrDefault(),
                    Employees = g.Select(x => x.emp.Name).ToList(),
                    Count = g.Count()
                });

            lstResult.Items.Add("========== ГРУППИРОВКА СПИСКА ==========");
            lstResult.Items.Add("");

            foreach (var group in groupedResult)
            {
                lstResult.Items.Add($" {group.Department} (Регион: {group.Region})");
                lstResult.Items.Add($"   Сотрудников: {group.Count}");
                foreach (string emp in group.Employees)
                {
                    lstResult.Items.Add(emp);
                }
                lstResult.Items.Add("");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            lstResult.Items.Clear();

            var employeesByRegion = from emp in employs
                                    join dep in departments on emp.Department equals dep.Name
                                    where dep.Reg.StartsWith("И")
                                    select new
                                    {
                                        EmployeeName = emp.Name,
                                        Department = emp.Department,
                                        Region = dep.Reg
                                    };

            lstResult.Items.Add("========== СОТРУДНИКИ ИЗ РЕГИОНОВ НА 'И' ==========");
            lstResult.Items.Add("");

            if (!employeesByRegion.Any())
            {
                lstResult.Items.Add("Сотрудники не найдены.");
            }
            else
            {
                foreach (var emp in employeesByRegion)
                {
                    lstResult.Items.Add($"Сотрудник: {emp.EmployeeName}");
                    lstResult.Items.Add($"Отдел: {emp.Department}");
                    lstResult.Items.Add($"Регион: {emp.Region}");
                    lstResult.Items.Add("----------------------------------------");
                }

                lstResult.Items.Add("");
                lstResult.Items.Add($"Всего найдено: {employeesByRegion.Count()} сотрудников");
            }
        }
        public class Department
        {
            public string Name { get; set; } 
            public string Reg { get; set; } 
        }

        public class Employ
        {
            public string Name { get; set; }       
            public string Department { get; set; } 
        }

    }
}

