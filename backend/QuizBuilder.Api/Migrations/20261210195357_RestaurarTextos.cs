using System.Text;
using Microsoft.EntityFrameworkCore.Migrations;

namespace QuizBuilder.Api.Migrations;

public partial class RestaurarTextos : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        Repair(migration, "Users", 1, "FullName", "Laura Méndez (Corp)");
        Repair(migration, "Users", 4, "FullName", "Sofía Ramírez (Colab Norte)");
        Repair(migration, "Users", 5, "FullName", "Miguel Ángel Torres (Colab Sur)");
        Repair(migration, "Quizzes", 1, "Description", "Encuesta interna de satisfacción y operación en sucursales.");
        Repair(migration, "Quizzes", 2, "Title", "Evaluación: Protocolo de Prendas Delicadas");
        Repair(migration, "Quizzes", 2, "Description", "Cuestionario técnico base para capacitación en tintorería.");
        Repair(migration, "Questions", 1, "Prompt", "¿Cómo calificas el abasto de insumos esta semana?");
        Repair(migration, "Questions", 2, "Prompt", "¿Los equipos de planchado operan sin incidencias?");
        Repair(migration, "Questions", 3, "Prompt", "¿Qué acción se realiza primero al recibir una prenda de seda con mancha de vino?");
        Repair(migration, "Questions", 4, "Prompt", "¿Cuál es la temperatura máxima recomendada para secado de lana fina?");
        Repair(migration, "Questions", 5, "Prompt", "¿Cuándo debe registrarse una incidencia en el ticket de recepción?");
        Repair(migration, "Options", 4, "OptionText", "Sí, al 100%");
        Repair(migration, "Options", 7, "OptionText", "Inspeccionar etiqueta, documentar daño y aplicar desmanchador neutro en prueba oculta");
        Repair(migration, "Options", 9, "OptionText", "Secado en plano a temperatura ambiente o ciclo en frío");
        Repair(migration, "Options", 11, "OptionText", "Planchado con vapor directo sin paño");
        Repair(migration, "Options", 13, "OptionText", "Antes de aceptar la prenda, frente al cliente y con evidencia fotográfica");
        Repair(migration, "Options", 14, "OptionText", "Solo si el cliente reclama después");
    }

    private static void Repair(MigrationBuilder migration, string table, int id, string column, string correct)
    {
        var original = Encoding.Latin1.GetString(Encoding.UTF8.GetBytes(correct));
        migration.UpdateData(table, ["Id", column], [id, original], [column], [correct]);
    }

    protected override void Down(MigrationBuilder migration)
    {
        // Volver al esquema anterior admite los acentos correctos.
    }
}
