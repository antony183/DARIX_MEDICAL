using System;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;
using DARIX_MEDICAL.Models;
using DARIX_MEDICAL.Services;

namespace DARIX_MEDICAL
{

public partial class Form1 : Form
{
    private readonly GestionTurnos gestion = new();
    private readonly Color navy = Color.FromArgb(15,23,42), teal = Color.FromArgb(13,148,136), bg = Color.FromArgb(241,245,249), muted = Color.FromArgb(100,116,139);
    private readonly Panel content = new();
    private readonly Label breadcrumb = new();
    private readonly Button[] nav = new Button[7];
    private readonly string[] dias = {"Lunes","Martes","Miércoles","Jueves","Viernes"};
    private readonly string[] horas = {"08:00","09:00","10:00","11:00","13:00","14:00","15:00","16:00"};
    private readonly string[] especialidades = {"Medicina general","Pediatría","Odontología","Cardiología","Dermatología"};
    public Form1()
    {
        InitializeComponent();
        AutoScaleMode = AutoScaleMode.None;
        Text = "DARIX MEDICAL | Gestión clínica";
        Font = new Font("Segoe UI", 11);
        MinimumSize = new Size(900,650);
        WindowState = FormWindowState.Maximized;
        BackColor = bg;
        var shell = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, RowCount=1, Margin=Padding.Empty };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,245));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        Controls.Add(shell);
        shell.BringToFront();
        var side = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, WrapContents=false, BackColor=navy, Padding=new Padding(16), AutoScroll=true };
        shell.Controls.Add(side,0,0);
        side.Controls.Add(new Label { Text="✚  DARIX", Font=new Font("Segoe UI",25,FontStyle.Bold), ForeColor=Color.White, Size=new Size(205,55), TextAlign=ContentAlignment.MiddleLeft });
        side.Controls.Add(new Label { Text="M E D I C A L", ForeColor=Color.MediumTurquoise, Size=new Size(205,38) });
        side.Controls.Add(new Label { Text="ÁREA ADMINISTRATIVA", ForeColor=Color.LightSlateGray, Font=new Font("Segoe UI",9), Size=new Size(205,38), TextAlign=ContentAlignment.BottomLeft });
        string[] names={"▦   Dashboard","＋   Registrar turno","☷   Visualizar turnos","⌕   Consultar paciente","▦   Agenda médica","▤   Reportes","↪   Salir"};
        Action[] actions={Inicio,Registrar,Visualizar,Consultar,Agenda,Reportes,()=>{if(MessageBox.Show("¿Cerrar el sistema? Los registros de esta sesión se perderán.","Salir",MessageBoxButtons.YesNo)==DialogResult.Yes) Close();}};
        for(int i=0;i<names.Length;i++) { int k=i; var b=Boton(names[i],navy); b.Size=new Size(205,49); b.TextAlign=ContentAlignment.MiddleLeft; b.Padding=new Padding(10,0,0,0); b.Margin=new Padding(0,4,0,4); b.Click+=(s,e)=>actions[k](); nav[i]=b; side.Controls.Add(b); }
        var right=new TableLayoutPanel { Dock=DockStyle.Fill, RowCount=2, ColumnCount=1, Margin=Padding.Empty };
        right.RowStyles.Add(new RowStyle(SizeType.Absolute,66)); right.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        shell.Controls.Add(right,1,0);
        var header=new Panel { Dock=DockStyle.Fill, BackColor=Color.White, Margin=Padding.Empty, Padding=new Padding(24,0,24,0) };
        breadcrumb.Dock=DockStyle.Fill; breadcrumb.TextAlign=ContentAlignment.MiddleLeft; breadcrumb.ForeColor=muted;
        var admin=new Label { Text="●  Administración", Dock=DockStyle.Right, Width=170, TextAlign=ContentAlignment.MiddleRight, ForeColor=teal };
        header.Controls.Add(breadcrumb); header.Controls.Add(admin); right.Controls.Add(header,0,0);
        content.Dock=DockStyle.Fill; content.Padding=new Padding(24); content.AutoScroll=true; right.Controls.Add(content,0,1);
        Inicio();
    }
    private Button Boton(string text,Color color) { var b=new Button { Text=text, BackColor=color, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand, Height=42, Font=new Font("Segoe UI",11,FontStyle.Bold) }; b.FlatAppearance.BorderSize=0; b.FlatAppearance.MouseOverBackColor=Color.FromArgb(15,118,110); return b; }
    private Label Etiqueta(string text,int size=11,bool bold=false) => new Label { Text=text, AutoSize=true, ForeColor=bold?navy:muted, Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular), Margin=new Padding(0,5,0,8) };
    private TableLayoutPanel Pagina(int index,string title,string subtitle)
    {
        while(content.Controls.Count>0) content.Controls[0].Dispose();
        for(int i=0;i<nav.Length;i++) nav[i].BackColor=i==index?teal:navy;
        breadcrumb.Text="Gestión clínica  /  "+title;
        var p=new TableLayoutPanel { Dock=DockStyle.Top, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink, ColumnCount=1, Padding=new Padding(0,0,0,12) };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); content.Controls.Add(p);
        p.Controls.Add(Etiqueta(title,25,true)); p.Controls.Add(Etiqueta(subtitle)); return p;
    }
    private Panel Tarjeta(string title,string value,Color accent)
    {
        var p=new Panel { Dock=DockStyle.Fill, Height=125, BackColor=Color.White, Margin=new Padding(0,8,12,8), Padding=new Padding(16) };
        var v=new Label { Text=value, Dock=DockStyle.Fill, Font=new Font("Segoe UI",27,FontStyle.Bold), ForeColor=accent, TextAlign=ContentAlignment.MiddleLeft };
        var t=new Label { Text=title, Dock=DockStyle.Top, Height=30, ForeColor=muted };
        p.Controls.Add(v); p.Controls.Add(t); return p;
    }
    private void Indicadores(TableLayoutPanel p)
    {
        var cards=new TableLayoutPanel { Dock=DockStyle.Top, Height=145, ColumnCount=4, RowCount=1 };
        for(int i=0;i<4;i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
        cards.Controls.Add(Tarjeta("Turnos registrados",gestion.Cantidad.ToString(),Color.RoyalBlue),0,0);
        cards.Controls.Add(Tarjeta("Disponibles",gestion.ObtenerDisponibles().ToString(),teal),1,0);
        cards.Controls.Add(Tarjeta("Prioritarios",gestion.ObtenerPrioritarios().ToString(),Color.DarkOrange),2,0);
        cards.Controls.Add(Tarjeta("Valor de consultas",gestion.ObtenerIngresos().ToString("C2",System.Globalization.CultureInfo.GetCultureInfo("en-US")),Color.MediumPurple),3,0); p.Controls.Add(cards);
    }
    private void Inicio()
    {
        var p=Pagina(0,"Panel de control","Resumen general de la actividad clínica semanal."); Indicadores(p); Grafico(p);
        p.Controls.Add(Etiqueta("Últimos turnos registrados",16,true));
        var t=gestion.ObtenerTurnos(); int n=Math.Min(5,t.Length); var ultimos=new Turno[n]; for(int i=0;i<n;i++) ultimos[i]=t[t.Length-1-i]; p.Controls.Add(Tabla(ultimos,230));
    }
    private void Grafico(TableLayoutPanel p)
    {
        p.Controls.Add(Etiqueta("Actividad semanal",16,true));
        var chart=new Panel { Dock=DockStyle.Top, Height=230, BackColor=Color.White, Margin=new Padding(0,0,12,12) };
        chart.Paint+=(s,e)=>{ var g=e.Graphics; g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias; var m=gestion.ObtenerDisponibilidad(); float w=Math.Max(1,(chart.ClientSize.Width-70)/5f); int bottom=185; using var brush=new SolidBrush(teal); using var pen=new Pen(Color.Gainsboro); using var font=new Font("Segoe UI",10); for(int j=0;j<=4;j++){int y=bottom-j*35;g.DrawLine(pen,35,y,chart.Width-15,y);g.DrawString((j*2).ToString(),font,Brushes.Gray,5,y-8);} for(int d=0;d<5;d++){int n=0;for(int h=0;h<8;h++)if(m[d,h])n++;float x=40+d*w+w*.25f;float bw=w*.5f;if(n>0)g.FillRectangle(brush,x,bottom-n*17.5f,bw,n*17.5f);g.DrawString(n.ToString(),font,Brushes.Black,x,bottom-n*17.5f-20);g.DrawString(dias[d],font,Brushes.Gray,x,bottom+10);} }; chart.Resize+=(s,e)=>chart.Invalidate(); p.Controls.Add(chart);
    }
    private TextBox Campo(TableLayoutPanel p,string label) { p.Controls.Add(Etiqueta(label,11,true)); var t=new TextBox { Dock=DockStyle.Top, Margin=new Padding(0,0,0,12), Font=new Font("Segoe UI",13) }; p.Controls.Add(t); return t; }
    private ComboBox Combo(TableLayoutPanel p,string label,string[] values) { p.Controls.Add(Etiqueta(label,11,true)); var c=new ComboBox { Dock=DockStyle.Top, DropDownStyle=ComboBoxStyle.DropDownList, Margin=new Padding(0,0,0,12) }; c.Items.AddRange(values); c.SelectedIndex=0; p.Controls.Add(c); return c; }
    private void Registrar()
    {
        var p=Pagina(1,"Registrar turno","Complete los datos del paciente y seleccione un horario.");
        var form=new TableLayoutPanel { Dock=DockStyle.Top, AutoSize=true, ColumnCount=2, BackColor=Color.White, Padding=new Padding(20) }; form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));p.Controls.Add(form);
        var a=new TableLayoutPanel { Dock=DockStyle.Top, AutoSize=true, ColumnCount=1, Padding=new Padding(0,0,15,0) };var b=new TableLayoutPanel { Dock=DockStyle.Top, AutoSize=true, ColumnCount=1, Padding=new Padding(15,0,0,0) };form.Controls.Add(a,0,0);form.Controls.Add(b,1,0);
        var ced=Campo(a,"Cédula (10 dígitos)");ced.MaxLength=10;var nom=Campo(a,"Nombres y apellidos");var edad=Campo(a,"Edad");var esp=Combo(a,"Especialidad",especialidades);
        var dia=Combo(b,"Día",dias);var hora=Combo(b,"Horario",horas);var valor=Campo(b,"Valor de consulta ($)");var prioridad=new CheckBox { Text="Atención prioritaria",AutoSize=true,Margin=new Padding(0,12,0,15) };b.Controls.Add(prioridad);
        var guardar=Boton("Guardar turno",teal);guardar.Dock=DockStyle.Top;guardar.Margin=new Padding(0,12,0,0);b.Controls.Add(guardar);
        guardar.Click+=(s,e)=>{try{string id=ced.Text.Trim();if(id.Length!=10)throw new ArgumentException("Ingrese 10 dígitos de cédula.");foreach(char c in id)if(c<'0'||c>'9')throw new ArgumentException("La cédula solo admite números.");if(!int.TryParse(edad.Text,out int years))throw new ArgumentException("Ingrese una edad entera válida.");if(!decimal.TryParse(valor.Text,out decimal price))throw new ArgumentException("Ingrese un valor numérico válido (use el separador decimal de Windows).");var paciente=new Paciente(id,nom.Text.Trim(),years,prioridad.Checked);gestion.RegistrarTurno(new Turno { Paciente=paciente,Especialidad=especialidades[esp.SelectedIndex],CodigoEspecialidad=(char)('A'+esp.SelectedIndex),Dia=dia.SelectedIndex,Horario=hora.SelectedIndex,ValorConsulta=price });MessageBox.Show("Turno registrado correctamente.","DARIX MEDICAL",MessageBoxButtons.OK,MessageBoxIcon.Information);Inicio();}catch(Exception ex){MessageBox.Show(ex.Message,"Validación",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};
    }
    private DataGridView Tabla(Turno[] turnos,int height=350)
    {
        var grid=new DataGridView { Dock=DockStyle.Top, Height=height, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false, RowHeadersVisible=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor=Color.White, BorderStyle=BorderStyle.None, SelectionMode=DataGridViewSelectionMode.FullRowSelect, EnableHeadersVisualStyles=false, ColumnHeadersHeight=40, RowTemplate={Height=36} };
        grid.ColumnHeadersDefaultCellStyle.BackColor=navy;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;grid.AlternatingRowsDefaultCellStyle.BackColor=bg;
        foreach(string name in new[]{"Cédula","Paciente","Edad","Especialidad","Día","Hora","Valor ($)","Prioritario"})grid.Columns.Add(name,name);
        foreach(var t in turnos)grid.Rows.Add(t.Paciente.Cedula,t.Paciente.Nombres,t.Paciente.Edad,t.Especialidad,dias[t.Dia],horas[t.Horario],t.ValorConsulta.ToString("F2"),t.Paciente.Prioritario?"Sí":"No");return grid;
    }
    private void Visualizar(){var p=Pagina(2,"Turnos registrados",$"Total de registros: {gestion.Cantidad}");p.Controls.Add(Tabla(gestion.ObtenerTurnos()));}
    private void Consultar(){var p=Pagina(3,"Consultar paciente","Busque los turnos mediante el número de cédula.");var id=Campo(p,"Cédula");id.MaxLength=10;var btn=Boton("Buscar paciente",teal);btn.Width=200;p.Controls.Add(btn);var status=Etiqueta("Ingrese una cédula para consultar.");p.Controls.Add(status);var grid=Tabla(Array.Empty<Turno>());p.Controls.Add(grid);btn.Click+=(s,e)=>{string value=id.Text.Trim();if(value.Length!=10||!System.Text.RegularExpressions.Regex.IsMatch(value, @"^[0-9]{10}$")){grid.Rows.Clear();status.Text="Cédula no válida.";MessageBox.Show("Ingrese una cédula de 10 dígitos.");return;}var result=gestion.BuscarPorCedula(value);grid.Rows.Clear();foreach(var t in result)grid.Rows.Add(t.Paciente.Cedula,t.Paciente.Nombres,t.Paciente.Edad,t.Especialidad,dias[t.Dia],horas[t.Horario],t.ValorConsulta.ToString("F2"),t.Paciente.Prioritario?"Sí":"No");status.Text=$"Resultados encontrados: {result.Length}";};}
    private void Agenda(){var p=Pagina(4,"Agenda médica","Disponibilidad semanal · Verde: libre · Rojo: ocupado");var m=gestion.ObtenerDisponibilidad();var grid=new TableLayoutPanel { Dock=DockStyle.Top, Height=440, ColumnCount=6,RowCount=9,BackColor=Color.White,Padding=new Padding(10) };for(int i=0;i<6;i++)grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/6));for(int i=0;i<9;i++)grid.RowStyles.Add(new RowStyle(SizeType.Percent,100f/9));grid.Controls.Add(Celda("Hora",navy,Color.White),0,0);for(int d=0;d<5;d++)grid.Controls.Add(Celda(dias[d],navy,Color.White),d+1,0);for(int h=0;h<8;h++){grid.Controls.Add(Celda(horas[h],bg,navy),0,h+1);for(int d=0;d<5;d++)grid.Controls.Add(Celda(m[d,h]?"Ocupado":"Libre",m[d,h]?Color.MistyRose:Color.Honeydew,m[d,h]?Color.DarkRed:Color.DarkGreen),d+1,h+1);}p.Controls.Add(grid);}
    private Label Celda(string text,Color back,Color fore)=>new Label {Text=text,Dock=DockStyle.Fill,BackColor=back,ForeColor=fore,TextAlign=ContentAlignment.MiddleCenter,Margin=new Padding(3)};
    private void Reportes(){var p=Pagina(5,"Reportes estadísticos","Resumen de turnos y capacidad de atención.");Indicadores(p);Grafico(p);var m=gestion.ObtenerDisponibilidad();var grid=new DataGridView { Dock=DockStyle.Top,Height=210,ReadOnly=true,AllowUserToAddRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White };foreach(string name in new[]{"Día","Ocupados","Disponibles"})grid.Columns.Add(name,name);for(int d=0;d<5;d++){int n=0;for(int h=0;h<8;h++)if(m[d,h])n++;grid.Rows.Add(dias[d],n,8-n);}p.Controls.Add(grid);}
}

}
