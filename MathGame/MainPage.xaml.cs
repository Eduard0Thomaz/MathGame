namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;
        int iLB2 = 0;
        int iLB3 = 0;
        float fR = 0.0f;

        int iAcertouCont = 0;
        int iErrouCont = 0;
        int questaoAtual = 1;

        int tempoRestante = 30;
        bool timerRodando = false;
        int timerId = 0;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();

            pickerDificuldade.SelectedIndex = 0;
        }

        private void pickerDificuldade_SelectedIndexChanged(object sender, EventArgs e)
        {
            timerRodando = false;
            timerId++;

            iAcertouCont = 0;
            iErrouCont = 0;
            questaoAtual = 1;
            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";

            GerarJogo();
        }

        private void IniciarTimer()
        {
            timerRodando = false;
            timerId++; 
            int meuTimerId = timerId; 

            tempoRestante = 30;
            lbTimer.Text = $"Tempo: {tempoRestante}s";

            timerRodando = true;

            Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                if (!timerRodando || timerId != meuTimerId) return false;

                tempoRestante--;
                lbTimer.Text = $"Tempo: {tempoRestante}s";

                if (tempoRestante <= 0)
                {
                    timerRodando = false;

                    MainThread.BeginInvokeOnMainThread(async () =>
                    {
                        if (timerId != meuTimerId) return;

                        iErrouCont++;
                        lbErrou.Text = $"Erros: {iErrouCont}";
                        imR.Source = "loose.png";

                        await DisplayAlertAsync("Um ser incapaz", "Muito lentoo kkkk", "OK");

                        imR.Source = "question.png";
                        AvancarQuestao();
                    });

                    return false;
                }

                return true;
            });
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            timerRodando = false;
            timerId++;

            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception)
            {
                await DisplayAlertAsync("Erro", "Digite um número válido!", "OK");

                IniciarTimer();
                GerarJogo();
                return;
            }

            if (fResult == fR)
            {
                iAcertouCont++;
                lbAcertou.Text = "Acertos: " + Convert.ToString(iAcertouCont);
                imR.Source = "win.png";
            }
            else
            {
                iErrouCont++;
                lbErrou.Text = $"Erros: {iErrouCont}";
                imR.Source = "loose.png";
            }

            await Task.Delay(1500);
            imR.Source = "question.png";

            AvancarQuestao();
        }

        private async void AvancarQuestao()
        {
            if (questaoAtual < 10)
            {
                questaoAtual++;
                await Task.Delay(1000);
                GerarJogo();
            }
            else
            {
                timerRodando = false;
                timerId++;
                await DisplayAlertAsync("Fim de Jogo", $"Fim do desafio!\nAcertos: {iAcertouCont}\nErros: {iErrouCont}", "Reiniciar");

                iAcertouCont = 0;
                iErrouCont = 0;
                questaoAtual = 1;
                lbAcertou.Text = "Acertos: 0";
                lbErrou.Text = "Erros: 0";
                GerarJogo();
            }
        }

        private void GerarJogo()
        {
            int limite = 10;
            if (pickerDificuldade.SelectedIndex == 1) limite = 50;
            if (pickerDificuldade.SelectedIndex == 2) limite = 100;

            iLB1 = rand.Next(1, limite);
            iLB2 = rand.Next(1, 5);
            iLB3 = rand.Next(1, limite);

            lbQuestao.Text = $"Questão: {questaoAtual}/10";
            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = (iLB1 * iLB3);
                    lb2.Text = "x";
                    break;

                case 4:
                    iLB1 = iLB1 * iLB3;
                    lb1.Text = Convert.ToString(iLB1);
                    fR = (iLB1 / iLB3);
                    lb2.Text = "÷";
                    break;
            }

            txR.Text = "";

            IniciarTimer();
        }
    }
}