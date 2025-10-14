using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Cadastro
{
    public partial class Frm_Cadastro: Form
    {
        public Frm_Cadastro()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Btn_Ativar_Click(object sender, EventArgs e)
        {
            // Ativando os Objetos ( Enabled )
            Grp_Temas.Enabled = true;      // Ativando o Grupo "Temas".
            Btn_Desativar.Enabled = true;  // Ativando o Botão "Desativar".
            Btn_Limpar.Enabled = true;     // Ativando o Botão "Limpar".
            Grp_Dados.Enabled = true;      // Ativando o Grupo "Dados Pessoais".
            Btn_Ativar.Enabled = false;    // Desativando o Botão "Ativar".
            Rad_Padrao.Checked = true;     // Ativa o Tema padrão ao clicar em "Ativar".
        }

        private void Btn_Desativar_Click(object sender, EventArgs e)
        {
            Grp_Temas.Enabled = false;     // Desativando o Grupo "Temas".
            Btn_Limpar.Enabled = false;    // Desativando o Botão "Limpar".
            Grp_Dados.Enabled = false;     // Desativando o Grupo "Dados Pessoais".
            Btn_Ativar.Enabled = true;     // Ativando o Botão "Ativar".
            Btn_Desativar.Enabled = false; // Desativando o Botão "Desativar";
            Rad_Padrao.Checked = false;    // Desmarcar a opção marcada nos temas.
            Rad_T1.Checked = false;        // Desativa os tema T1.
            Rad_T2.Checked = false;        // Desativa os tema T2.
            Rad_T3.Checked = false;        // Desativa os tema T3.
            Rad_T4.Checked = false;        // Desativa os tema T4.
            BackgroundImage = null;        // Removendo a imagem de fundo.

            //Desativa o Botão Selecionado.
            Rad_Masculino.Checked = false;
            Rad_Feminino.Checked = false;
            Rad_Outros.Checked = false;

            //Desativa as Imagens representativas.
            Pic_Feminino.Visible = false;
            Pic_Masculino.Visible = false;
            Pic_Outros.Visible = false;
        }

        private void Btn_Limpar_Click(object sender, EventArgs e)
        {
            Controls.Clear(); // Limpar os Dados
            InitializeComponent(); // Inicializar os Objetos.
        }

        private void Rad_Masculino_CheckedChanged(object sender, EventArgs e)
        {
            Pic_Masculino.Image = Properties.Resources.masculino; // Inserindo Imagem Representativa "Masculino".
            Pic_Masculino.Visible = true;   // Mostrar a Imegem Masculina.
            Pic_Feminino.Visible = false;   // Não Mostra a Imagem Feminina.
            Pic_Outros.Visible = false;     // Não mostra a Imagem Outros.
            Txt_Genero.Text = "Masculino";  // Caica de Texto recebe "Masculino".

        }

        private void Rad_Feminino_CheckedChanged(object sender, EventArgs e)
        {
            Pic_Feminino.Image = Properties.Resources.feminino; // Inserindo Imagem Representativa "Feminino"
            Pic_Feminino.Visible = true;    // Mostrar a Imagem Feminina.
            Pic_Masculino.Visible = false;  // Não Mostra a Imagem Masculina.
            Pic_Outros.Visible = false;     // Não Mostra a Imagem Outros.
            Txt_Genero.Text = "Feminino";   // Caixa de Texto recebe "Feminino".
        }

        private void Rad_Outros_CheckedChanged(object sender, EventArgs e)
        {
            Pic_Outros.Image = Properties.Resources.duvida; // Inserindo Imagens Representativa "duvida".
            Pic_Outros.Visible = true;          // Mostrar a Imagem Outros.
            Pic_Masculino.Visible = false;      // Não Mostra a Imagem Masculino.
            Pic_Feminino.Visible = false;       // Não Mostra a Imagem Feminino.
            Txt_Genero.Text = Rad_Outros.Text;  // Caixa de Texto recebe "Outros".
        }


        private void Btn_Nome_Click(object sender, EventArgs e)
        {
            Lbl_Result.Text = Txt_Nome.Text; // Enviando o Nome Digitado para o Resultado.
        }

        private void Btn_Sobrenome_Click(object sender, EventArgs e)
        {
            Lbl_Result.Text = Txt_Sobrenome.Text; // Enviando o Sobrenome Digitado para o Resultado.
        }

        private void Btn_Genero_Estado_Civil_Click(object sender, EventArgs e)
        {
            // Lbl_Result.Text = $"{Txt_Genero.Text} - {Cmb_Estado_Civil.Text}"; INTERPOLAÇÂO!!!!!!!!!!
            Lbl_Result.Text = Txt_Genero.Text + " - " + Cmb_Estado_Civil.Text;
        }

        private void Btn_Nascimento_Bairro_Click(object sender, EventArgs e)
        {
            Lbl_Result.Text = Msk_Nascimento + " - " + Txt_Bairro.Text; // Enviando as informações para o Resultado.
        }

        private void Btn_CEP_Celular_Click(object sender, EventArgs e)
        {
            Lbl_Result.Text = Msk_CEP + " - " + Msk_Celular; // Enviando as informações ( CEP, Celular ) para o Resultado.
        }

        private void Btn_Email_Click(object sender, EventArgs e)
        {
            Lbl_Result.Text = Txt_Email.Text; // Enviando o Email para o Resultado.
        }

        private void Rad_Padrao_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundImage = Properties.Resources.earth; // Adicionando Imagem de fundo do Tema Padrão.
            BackgroundImageLayout = ImageLayout.Stretch;  // Ajustando a Imagem de fundo do Tema Padrão.
            Grp_Temas.ForeColor = Color.CadetBlue;
            Grp_Dados.ForeColor = Color.CadetBlue;
        }

        private void Rad_T1_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundImage = Properties.Resources.A1;   // Adicionando a Imagem de fundo no Tema 1
            BackgroundImageLayout = ImageLayout.Stretch; // Ajustando a Iamgem de fundo do Tema 1.
            Grp_Temas.ForeColor = Color.CornflowerBlue;
            Grp_Dados.ForeColor = Color.CornflowerBlue;
        }

        private void Rad_T2_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundImage = Properties.Resources.A1branco;  // Adicionando Imagem de fundo no Tema 2.
            BackgroundImageLayout = ImageLayout.Stretch;      // Ajustando a Imagem de fundo do Tema 2.
            Grp_Temas.ForeColor = Color.White;
            Grp_Dados.ForeColor = Color.White;
        }

        private void Rad_T3_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundImage = Properties.Resources.A1roxo; // Adicionando Imagem de fundo no Tema 3.
            BackgroundImageLayout = ImageLayout.Stretch;   // Ajustando a Imagem de fundo do Tema 3.
            Grp_Temas.ForeColor = Color.Violet;
            Grp_Dados.ForeColor = Color.Violet;
        }

        private void Rad_T4_CheckedChanged(object sender, EventArgs e)
        {
            BackgroundImage = Properties.Resources.A2red; // Adicionando Imagem de fundo no Tema 4.
            BackgroundImageLayout = ImageLayout.Stretch;  // Ajustando a Imagem de fundo do Tema 4.
            Grp_Temas.ForeColor = Color.Red;
            Grp_Dados.ForeColor = Color.Red;
        }

        private void Btn_Enviar_Tudo_Click(object sender, EventArgs e)
        {
            Frm_Confirmacao confirmacao = new Frm_Confirmacao(); // Instanciando (Criando) o objeto confirmação para acessar a Tela de Confirmação.
            confirmacao.Lbl_Result_2.Text = 
                Txt_Nome.Text + " " + Txt_Sobrenome.Text +                   // Enviando o Nome e Sobrenome para a Tela 2.
                "\n\n" + Txt_Genero.Text + " - " + Cmb_Estado_Civil.Text +   // Enviando o Genero e Estado Civil para a Tela 2.
                "\n\n" + Msk_Nascimento.Text + " - " + Txt_Bairro.Text +     // Enviando o Nascimento e Bairoo para a Tela 2.
                "\n\n" + Msk_CEP.Text + " - " + Msk_Celular.Text +           // Enviando o CEP e Celular para a tela 2.
                "\n\n" + Txt_Email.Text;                                     // Enviando o E-mail para a Tela 2.
            confirmacao.BackgroundImage = BackgroundImage;             // Passando o Tema selecionado para a Tela 2.
            confirmacao.BackgroundImageLayout = ImageLayout.Stretch;   // Ajustando a Imagem do Tema na Tela 2.
            confirmacao.Show(); // Mostrando a Tela de Confirmação. (Forms2)
            Hide();             // Ocultando a Tela de Cadastro. obs: Fecha a janela anterior para mostrar so a NOVA.
        }

        private void Frm_Cadastro_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // Encerrando o Aplicativo.
        }
    }
}
