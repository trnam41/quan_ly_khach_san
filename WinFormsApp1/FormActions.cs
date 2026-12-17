using QuanLyKhachSan.DataAccess.Utilities;

namespace QuanLyKhachSan.View;

internal static class FormActions
{
    public static async Task RunAsync(Form form, Func<Task> action)
    {
        if (!form.Enabled)
            return;

        form.Enabled = false;
        form.UseWaitCursor = true;
        try
        {
            await action();
        }
        catch (EntityValidationException ex)
        {
            var messages = string.Join(Environment.NewLine, ex.Errors.Select(error => error.ErrorMessage));
            MessageBox.Show(form, messages, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(form, ex.Message, "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!form.IsDisposed)
            {
                form.UseWaitCursor = false;
                form.Enabled = true;
            }
        }
    }

    public static bool Confirm(Form form, string message) =>
        MessageBox.Show(form, message, form.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static string? ChooseExport(Form form, string suggestedName)
    {
        using var dialog = new SaveFileDialog { Filter = "Tệp CSV (*.csv)|*.csv|Tệp Excel (*.xlsx)|*.xlsx", FileName = suggestedName };
        return dialog.ShowDialog(form) == DialogResult.OK ? dialog.FileName : null;
    }

    public static void Bind<T>(DataGridView grid, IEnumerable<T> rows) => grid.DataSource = rows.ToList();
}