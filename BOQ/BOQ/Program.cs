using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;


namespace BOQ
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {
            Application.OpenForms.Cast<Form>().ToList().ForEach(f => f.BackColor = Color.LemonChiffon);

            try
            {

                QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
                /*string userDbDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BOQ");
                string userDbFile = Path.Combine(userDbDir, "boq_billing.mdf");

                // 2) Ensure folder exists
                Directory.CreateDirectory(userDbDir);

                // 3) If user ke paas DB nahi, to seed se copy karo
                //    Seed location = app install folder ke andar "SeedDb\boq_billing.mdf"
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string seedDbFile = Path.Combine(appDir, "SeedDB", "boq_billing.mdf");
                MessageBox.Show(seedDbFile);
                if (!File.Exists(userDbFile))
                {
                    if (!File.Exists(seedDbFile))
                    {
                        MessageBox.Show("Seed database not found: " + seedDbFile,
                                        "BOQ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Environment.Exit(1);  // Properly close instead of doing nothing
                    }
                    File.Copy(seedDbFile, userDbFile, overwrite: false);
                }


                // 4) Tell ADO.NET: |DataDirectory| = %LocalAppData%\BOQ
                AppDomain.CurrentDomain.SetData("DataDirectory", userDbDir);
                MessageBox.Show("AppDir: " + appDir + "\nSeedDB: " + seedDbFile,
                    "Debug Path", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // LocalAppData\BOQ folder banado
            string userDbDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BOQ");
                Directory.CreateDirectory(userDbDir);*/

                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                if (string.IsNullOrEmpty(localAppData))
                {
                    localAppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                }

                if (string.IsNullOrEmpty(localAppData))
                {
                    MessageBox.Show("Error: Could not resolve LocalAppData or ProgramData folder!",
                                    "BOQ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2) Define paths
                string userDbDir = Path.Combine(localAppData, "BOQ");
                string userDbFile = Path.Combine(userDbDir, "boq_billing.mdf");
                Directory.CreateDirectory(userDbDir);

                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string seedDbFile = Path.Combine(appDir, "SeedDB", "boq_billing.mdf");

                // Debug check
                /*MessageBox.Show("LocalAppData = " + localAppData +
                                "\nUserDbFile = " + userDbFile +
                                "\nSeedDbFile = " + seedDbFile,
                                "Debug Paths", MessageBoxButtons.OK, MessageBoxIcon.Information);*/

                // 3) Copy if not exists
                if (!File.Exists(userDbFile))
                {
                    if (!File.Exists(seedDbFile))
                    {
                        MessageBox.Show("Error: Seed database not found at " + seedDbFile,
                                        "BOQ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    File.Copy(seedDbFile, userDbFile, overwrite: false);
                   // MessageBox.Show("Database copied successfully to:\n" + userDbFile,
                               //     "BOQ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // 4) Set DataDirectory
                AppDomain.CurrentDomain.SetData("DataDirectory", userDbDir);

                //MessageBox.Show("DataDirectory set to:\n" + userDbDir,
                  //              "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5) Run App
               
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.ThreadException += (sender, args) =>
                {
                    MessageBox.Show("Unexpected error: " + args.Exception.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };
                //MessageBox.Show("Using DB: " + Path.Combine(userDbDir, "boq_billing.mdf"));

                Application.OpenForms.Cast<Form>().ToList().ForEach(f => f.BackColor = Color.LemonChiffon);
                Application.ApplicationExit += (s, e) =>
                {
                    foreach (Form f in Application.OpenForms)
                    {
                        f.BackColor = Color.LemonChiffon;
                    }
                };

                Application.Run(new Start());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Startup Error: " + ex.ToString(),
                                "BOQ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
