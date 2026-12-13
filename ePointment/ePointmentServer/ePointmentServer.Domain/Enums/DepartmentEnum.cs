using Ardalis.SmartEnum;

namespace ePointmentServer.Domain.Enums
{
    public sealed class DepartmentEnum: SmartEnum<DepartmentEnum>
    {
        public static readonly DepartmentEnum Acil = new("acil", 1);

        public static readonly DepartmentEnum Radyoloji  = new("Radyoloji", 2);

        public static readonly DepartmentEnum kardiyoloji  = new("kardiyoloji", 3);

        public static readonly DepartmentEnum Dermatoloji = new("Dermatoloji", 4);

        public static readonly DepartmentEnum Endokrinoloji = new("endokrinoloji", 5);

        public static readonly DepartmentEnum Ortopedi = new("Ortopedi", 6);

        public static readonly DepartmentEnum Hematoloji = new("Hematoloji ", 7);

        public static readonly DepartmentEnum Nöroloji = new("nöroloji", 8);

        public static readonly DepartmentEnum Psikiyatri = new("Psikiyatri", 9);

        public static readonly DepartmentEnum Pediatri = new("Pediatri", 10);

        public static readonly DepartmentEnum Nefroloji = new("Nefroloji", 11);




        public DepartmentEnum(string name ,int value): base(name ,value)
        {
               
        }
    }
}
