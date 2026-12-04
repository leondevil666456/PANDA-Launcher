using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PandaLauncher;

public sealed class MainForm : Form
{
private readonly Label status = new();


C#
public MainForm()
{
    Text = "PANDA Launcher";
    ClientSize = new Size(760, 500);
    MinimumSize = new Size(700, 480);
    StartPosition = FormStartPosition.CenterScreen;
    BackColor = Color.FromArgb(20, 24, 34);
    ForeColor = Color.White;
    Font = new Font("Segoe UI", 10);

    Controls.Add(new Label
    {
        Text = "🐼 PANDA LAUNCHER",
        Font = new Font("Segoe UI", 25, FontStyle.Bold),
        ForeColor = Color.White,
        AutoSize = true,
        Location = new Point(34, 28)
    });

    Controls.Add(new Label
    {
        Text = "Твой игровой центр Minecraft",
        ForeColor = Color.LightGray,
        AutoSize = true,
        Location = new Point(39, 82)
    });

    var panel = new Panel
    {
        Location = new Point(34, 135),
        Size = new Size(680, 250),
        BackColor = Color.FromArgb(31, 38, 53)
    };
    Controls.Add(panel);

    var java = MakeButton("ЗАПУСТИТЬ JAVA", 35, 45);
    java.Click += (_, _) => Launch("minecraft://");
    panel.Controls.Add(java);

    var bedrock = MakeButton("ЗАПУСТИТЬ BEDROCK", 280, 45);
    bedrock.Click += (_, _) => Launch(
        "shell:AppsFolder\\Microsoft.MinecraftUWP_8wekyb3d8bbwe!App");
    panel.Controls.Add(bedrock);

    panel.Controls.Add(new Label
    {
        Text = "Для игры нужна официальная установка Minecraft\n" +
               "и авторизация через Microsoft/Minecraft.",
        AutoSize = true,
        ForeColor = Color.LightGray,
        Location = new Point(35, 125)
    });

    status.Text = "Готов к запуску";
    status.AutoSize = true;
    status.Location = new Point(39, 420);
    status.ForeColor = Color.LightGreen;
    Controls.Add(status);
}

private static Button MakeButton(string text, int x, int y)
{
    return new Button
    {
        Text = text,
        Location = new Point(x, y),
        Size = new Size(210, 50),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(91, 110, 245),
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        Cursor = Cursors.Hand
    };
}

private void Launch(string address)
{
    try
    {
        Process.Start(new ProcessStartInfo(address)
        {
            UseShellExecute = true
        });
        status.Text = "Запускаем Minecraft...";
    }
    catch (Exception ex)
    {
        status.Text = "Ошибка: " + ex.Message;
    }
}
}
