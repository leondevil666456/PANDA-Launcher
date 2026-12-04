using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PandaLauncher;

public class MainForm : Form
{
    private Label status;

    public MainForm()
    {
        Text = "PANDA Launcher";
        Size = new Size(760, 500);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(20, 24, 34);
        ForeColor = Color.White;

        Label title = new Label();
        title.Text = "PANDA LAUNCHER";
        title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
        title.AutoSize = true;
        title.Location = new Point(35, 35);
        Controls.Add(title);

        Button java = new Button();
        java.Text = "ЗАПУСТИТЬ JAVA";
        java.Size = new Size(220, 55);
        java.Location = new Point(80, 170);
        java.Click += (s, e) => Launch("minecraft://");
        Controls.Add(java);

        Button bedrock = new Button();
        bedrock.Text = "ЗАПУСТИТЬ BEDROCK";
        bedrock.Size = new Size(220, 55);
        bedrock.Location = new Point(400, 170);
        bedrock.Click += (s, e) => Launch(
            "shell:AppsFolder\\Microsoft.MinecraftUWP_8wekyb3d8bbwe!App");
        Controls.Add(bedrock);

        status = new Label();
        status.Text = "Готов к запуску";
        status.AutoSize = true;
        status.Location = new Point(40, 350);
        Controls.Add(status);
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
        catch
        {
            status.Text = "Не удалось открыть игру";
        }
    }
}
