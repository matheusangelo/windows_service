using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace email
{
    public partial class Service1 : ServiceBase
    {
        private Timer _timer;

        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            // Agenda primeira execução
            AgendarProximaExecucao();
        }
        //sc.exe create observabilidade binPath= "C:\Projetos\csharp\email\email\bin\Debug\email.exe"
        //sc.exe start observabilidade"

        private void AgendarProximaExecucao()
        {
            // Hora alvo = 10:00
            DateTime agora = DateTime.Now;
            DateTime proximaExecucao = new DateTime(
                agora.Year, agora.Month, agora.Day, 10, 0, 0);

            // Se já passou das 10h hoje → agenda para amanhã
            if (agora > proximaExecucao)
                proximaExecucao = proximaExecucao.AddDays(1);

            // Garante que seja dia útil (Seg a Sex)
            while (proximaExecucao.DayOfWeek == DayOfWeek.Saturday ||
                   proximaExecucao.DayOfWeek == DayOfWeek.Sunday)
            {
                proximaExecucao = proximaExecucao.AddDays(1);
            }

            // Calcula diferença em ms
            double intervalo = (proximaExecucao - agora).TotalMilliseconds;

            // Cria ou reinicia timer
            _timer?.Stop();
            _timer = new Timer(intervalo);
            _timer.Elapsed += (s, e) => ExecutarTarefa();
            _timer.AutoReset = false; // roda apenas uma vez
            _timer.Start();
        }

        private void ExecutarTarefa()
        {
            try
            {
                string caminho = @"C:\Temp\logServico.txt";
                string conteudo = $"Execução em {DateTime.Now}{Environment.NewLine}";

                File.AppendAllText(caminho, conteudo);
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry("Erro no serviço: " + ex.Message);
            }

            // Agenda a próxima execução (dia seguinte útil às 10h)
            AgendarProximaExecucao();
        }

        protected override void OnStop()
        {
            _timer?.Stop();
            _timer?.Dispose();
        }
    }
}
