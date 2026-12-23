
using System;using System.Collections.Generic;using System.Drawing;using System.IO;using System.Text;using System.Threading;
using System.Windows.Forms;
namespace PortableIME{
 public class MainForm:Form{
  TextBox code;Label cand;Dictionary<string,List<string>> table=new Dictionary<string,List<string>>();
  List<string> current=new List<string>();
  [STAThread]static void Main(){Application.EnableVisualStyles();Application.Run(new MainForm());}
  public MainForm(){
   Text="Portable IME 無蝦米輸入";ClientSize=new Size(620,142);FormBorderStyle=FormBorderStyle.None;
   TopMost=true;StartPosition=FormStartPosition.Manual;Color[] pastels={Color.FromArgb(255,240,245),Color.FromArgb(240,248,255),Color.FromArgb(240,255,240),Color.FromArgb(255,250,220),Color.FromArgb(245,240,255),Color.FromArgb(230,255,250)};
   BackColor=Color.FromArgb(20,30,90);Font=new Font("Microsoft JhengHei UI",14);
   LoadTable();
   var head=new Label{Text="Portable IME 無蝦米輸入",Location=new Point(15,6),Size=new Size(200,22),Font=new Font("Microsoft JhengHei UI",11,FontStyle.Bold),ForeColor=Color.White,BackColor=Color.Transparent};
   Controls.Add(head);
   var title=new Label{Text="輸入字根，空白送出第1字，數字鍵選字",Location=new Point(220,7),Size=new Size(290,20),Font=new Font("Microsoft JhengHei UI",10),ForeColor=Color.White,BackColor=Color.Transparent};
   code=new TextBox{Location=new Point(15,46),Size=new Size(220,40),Font=new Font("Consolas",20),BackColor=Color.FromArgb(242,244,247)};
   cand=new Label{Location=new Point(250,46),Size=new Size(355,40),Font=new Font("Microsoft JhengHei UI",20),ForeColor=Color.Yellow};
   code.TextChanged+=delegate{UpdateCand();};
   code.KeyDown+=delegate(object s,KeyEventArgs e){
    if(e.KeyCode==Keys.Space&&current.Count>0){e.SuppressKeyPress=true;SendText(current[0]);}
    else if(e.KeyCode>=Keys.D1&&e.KeyCode<=Keys.D9){int i=(int)e.KeyCode-(int)Keys.D1;if(i<current.Count){e.SuppressKeyPress=true;SendText(current[i]);}}
    else if(e.KeyCode==Keys.Escape){code.Clear();current.Clear();cand.Text="";}
   };
   var wa=Screen.PrimaryScreen.WorkingArea;Location=new Point(wa.Left+(wa.Width-Width)/2,wa.Bottom-Height-12);
   MouseEventHandler drag=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left){Capture=false;Message m=Message.Create(Handle,0xA1,new IntPtr(2),IntPtr.Zero);WndProc(ref m);}};
   MouseDown+=drag;head.MouseDown+=drag;title.MouseDown+=drag;cand.MouseDown+=drag;
   Paint+=delegate(object sender,PaintEventArgs e){e.Graphics.DrawRectangle(Pens.SteelBlue,0,0,ClientSize.Width-1,ClientSize.Height-1);};
   var close=new Button{Text="✕",Font=new Font("Microsoft JhengHei UI",16,FontStyle.Bold),Size=new Size(48,40),Location=new Point(ClientSize.Width-52,4),BackColor=Color.LightCoral,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
   close.Click+=delegate{Close();};var mini=new Button{Text="—",Font=new Font("Microsoft JhengHei UI",16,FontStyle.Bold),Size=new Size(48,40),Location=new Point(ClientSize.Width-104,4),BackColor=Color.SteelBlue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
   mini.Click+=delegate{WindowState=FormWindowState.Minimized;};Controls.Add(mini);
   Controls.Add(close);mini.BringToFront();close.BringToFront();
   var edit=new Button{Text="編修字根表",Size=new Size(130,36),Location=new Point(470,94),Font=new Font("Microsoft JhengHei UI",13),BackColor=Color.LightGreen,FlatStyle=FlatStyle.Flat};
   edit.Click+=delegate{EditTable();};Controls.Add(edit);
   var rpath=new System.Drawing.Drawing2D.GraphicsPath();int rr=24;
   rpath.AddArc(0,0,rr,rr,180,90);rpath.AddArc(Width-rr,0,rr,rr,270,90);rpath.AddArc(Width-rr,Height-rr,rr,rr,0,90);rpath.AddArc(0,Height-rr,rr,rr,90,90);rpath.CloseFigure();
   Region=new Region(rpath);
   Paint+=delegate(object sender,PaintEventArgs e){
    using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle,Color.FromArgb(30,40,140),Color.FromArgb(5,5,10),90f))
     e.Graphics.FillRectangle(brush,ClientRectangle);};
   foreach(Control c in Controls)if(c is Label){c.BackColor=Color.Transparent;c.ForeColor=c==cand?Color.Yellow:Color.White;c.Cursor=Cursors.SizeAll;}Cursor=Cursors.SizeAll;
   Controls.AddRange(new Control[]{title,code,cand});title.Cursor=Cursors.SizeAll;cand.Cursor=Cursors.SizeAll;cand.BackColor=Color.Transparent;Shown+=delegate{code.Focus();};Activated+=delegate{if(WindowState==FormWindowState.Normal)code.Focus();};
  }
  void UpdateCand(){
   string key=code.Text.Trim().ToLower();List<string> v;
   current=table.TryGetValue(key,out v)?v:new List<string>();
   var sb=new StringBuilder();
   for(int i=0;i<current.Count&&i<9;i++){if(i>0)sb.Append("  ");sb.Append(i+1).Append(".").Append(current[i]);}
   cand.Text=sb.ToString();
  }
  void SendText(string text){
   code.Clear();current.Clear();cand.Text="";
   Hide();Thread.Sleep(90);
   string esc=text.Replace("{","{{}").Replace("}","{}}").Replace("+","{+}").Replace("^","{^}").Replace("%","{%}").Replace("~","{~}").Replace("(","{(}").Replace(")","{)}").Replace("[","{[}").Replace("]","{]}");
   try{SendKeys.SendWait(esc);}catch{}
   Show();code.Focus();
  }
  string EmbeddedTable=Encoding.UTF8.GetString(Convert.FromBase64String(TableData.Base64));
  void EditTable(){
   string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"table.txt");
   var f=new Form{Text="編修字根表",ClientSize=new Size(700,600),Font=new Font("Microsoft JhengHei UI",13)};
   var box=new TextBox{Multiline=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Both,Font=new Font("Consolas",14),
    Text=File.Exists(path)?File.ReadAllText(path,Encoding.UTF8):EmbeddedTable};
   var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=56,FlowDirection=FlowDirection.LeftToRight};
   var import=new Button{Text="開啟匯入",Width=180,Height=50,BackColor=Color.LightBlue,Font=new Font("Microsoft JhengHei UI",14)};
   import.Click+=delegate{using(var d=new OpenFileDialog{Filter="碼表|*.cin;*.txt|所有檔案|*.*"}){if(d.ShowDialog()==DialogResult.OK)box.Text=File.ReadAllText(d.FileName,Encoding.UTF8);}};
   var save=new Button{Text="儲存",Width=180,Height=50,BackColor=Color.LightGreen,Font=new Font("Microsoft JhengHei UI",14)};
   bottom.Controls.Add(import);bottom.Controls.Add(save);
   save.Click+=delegate{File.WriteAllText(path,box.Text,Encoding.UTF8);LoadTable();MessageBox.Show("已儲存到 exe 旁的 table.txt，搬移時 exe 和 table.txt 要一起帶");f.Close();};
   f.Controls.Add(box);f.Controls.Add(bottom);f.ShowDialog();
  }
  void LoadTable(){table.Clear();
   string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"table.txt");
   string[] lines=File.Exists(path)?File.ReadAllLines(path,Encoding.UTF8):EmbeddedTable.Split('\n');
   bool hasCharDef=Array.Exists(lines,delegate(string x){return x.Trim().StartsWith("%chardef begin");});bool inChar=false;
   try{foreach(var raw in lines){
    string line=raw.Trim();if(line.StartsWith("%chardef begin")){inChar=true;continue;}if(line.StartsWith("%chardef end"))break;if(hasCharDef&&!inChar)continue;
    if(line==""||line.StartsWith("%")||line.StartsWith("#"))continue;
    var p=line.Split(new[]{' ','\t'},2,StringSplitOptions.RemoveEmptyEntries);
    if(p.Length!=2)continue;
    string key=p[0].Trim().ToLower();string val=p[1].Trim();
    if(key==""||val=="")continue;
    List<string> list;if(!table.TryGetValue(key,out list)){list=new List<string>();table[key]=list;}
    if(!list.Contains(val))list.Add(val);
   }}catch{}
  }
 }
}
