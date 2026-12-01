using System.Web.UI.WebControls;

namespace LibroTrueque.Clases
{
    /// <summary>
    /// Listas fijas que se usan en varios formularios (grados y estado físico),
    /// para que todos los padres escriban el grado de la misma forma
    /// y la búsqueda por grado funcione bien.
    /// </summary>
    public static class Listas
    {
        public static readonly string[] Grados =
        {
            "1ro Primaria", "2do Primaria", "3ro Primaria", "4to Primaria", "5to Primaria", "6to Primaria",
            "1ro Secundaria", "2do Secundaria", "3ro Secundaria", "4to Secundaria", "5to Secundaria", "6to Secundaria"
        };

        public static readonly string[] EstadosFisicos = { "Nuevo", "Bueno", "Usado" };

        /// <summary>
        /// Llena un DropDownList con los grados.
        /// El primer elemento tiene valor vacío ("Selecciona..." o "Todos los grados").
        /// </summary>
        public static void LlenarGrados(DropDownList lista, string textoPrimero)
        {
            lista.Items.Clear();
            lista.Items.Add(new ListItem(textoPrimero, ""));
            foreach (string grado in Grados)
            {
                lista.Items.Add(new ListItem(grado, grado));
            }
        }

        public static void LlenarEstados(DropDownList lista)
        {
            lista.Items.Clear();
            lista.Items.Add(new ListItem("Selecciona...", ""));
            foreach (string estado in EstadosFisicos)
            {
                lista.Items.Add(new ListItem(estado, estado));
            }
        }
    }
}
