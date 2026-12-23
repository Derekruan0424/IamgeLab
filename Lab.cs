using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
public class Lab:Form {
 PictureBox a=new PictureBox(),b=new PictureBox();
 Label info,stat,para; NumericUpDown n=new NumericUpDown(); ComboBox op=new ComboBox();
 Bitmap src,res; byte[] jpg; string file; Button run,reset;
 Label L(string s,int x,int y,int w,int h,int size,bool bold=false){
 var l=new Label{Text=s,Bounds=new Rectangle(x,y,w,h),Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),TextAlign=ContentAlignment.MiddleLeft};Controls.Add(l);return l;}
 Button B(string s,int x,int y,int w,Action fn){
 var c=new Button{Text=s,Bounds=new Rectangle(x,y,w,44),BackColor=Color.FromArgb(0,110,113),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};c.FlatAppearance.BorderSize=0;c.Click+=(o,e)=>{try{fn();}catch(Exception ex){MessageBox.Show(ex.Message);}};Controls.Add(c);return c;}
 public Lab(){
 Text="图像处理系统";Font=new Font("Microsoft YaHei UI",19,GraphicsUnit.Pixel);ClientSize=new Size(1120,650);AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;BackColor=Color.FromArgb(241,246,248);ForeColor=Color.FromArgb(22,50,69);
 L("图像处理系统",24,12,250,51,31,true);
 B("打开图片",666,16,130,()=>{using(var d=new OpenFileDialog{Filter="图像|*.jpg;*.jpeg;*.bmp;*.png"})if(d.ShowDialog()==DialogResult.OK)Open(d.FileName);});
 reset=B("恢复原图",812,16,130,Restore);
 B("保存结果",958,16,138,()=>{if(res==null)return;using(var d=new SaveFileDialog{Filter=jpg==null?"PNG|*.png":"JPEG|*.jpg"})if(d.ShowDialog()==DialogResult.OK)SaveResult(d.FileName);});
 op.SetBounds(24,90,240,38);op.DropDownStyle=ComboBoxStyle.DropDownList;op.Items.AddRange(new object[]{"亮度调整","二值化","中值滤波","Sobel 边缘检测","JPEG 压缩"});Controls.Add(op);
 para=L("",300,80,165,50,20);n.SetBounds(466,90,115,38);Controls.Add(n);
 op.SelectedIndexChanged+=(o,e)=>{int k=op.SelectedIndex;para.Text=new[]{"亮度增量","灰度阈值","窗口边长","梯度阈值","图像质量"}[k];n.Minimum=k==0?-255:k==2?3:k==4?1:0;n.Maximum=k==2?7:k==4?100:255;n.Increment=k==2?2:1;n.Value=new[]{45,128,3,100,30}[k];};op.SelectedIndex=0;
 run=B("执行处理",610,83,145,Process);L("每次处理均从左侧原图开始",800,79,300,50,19);
 L("原始图像",24,145,260,44,23,true);L("处理结果",572,145,260,44,23,true);
 foreach(var p in new[]{a,b}){p.SetBounds(p==a?24:572,196,524,350);p.SizeMode=PictureBoxSizeMode.Zoom;p.BackColor=Color.White;Controls.Add(p);}
 info=L("请打开本地图片",24,552,1080,41,20);stat=L("",24,594,1080,42,21,true);stat.ForeColor=Color.Teal;
 }
 void Open(string path){using(var i=Image.FromFile(path))src=new Bitmap(i);file=path;a.Image=src;info.Text=Path.GetFileName(path)+"     /     "+src.Width+" × "+src.Height+" px     /     "+new FileInfo(path).Length+" 字节";Restore();}
 void Restore(){if(src==null)return;jpg=null;res=new Bitmap(src);b.Image=res;stat.Text="原图预览    ·    左右图像一致";}
 void SaveResult(string path){if(jpg!=null)File.WriteAllBytes(path,jpg);else res.Save(path,ImageFormat.Png);}
 static byte[] Data(Bitmap im,byte[] put=null){var d=im.LockBits(new Rectangle(0,0,im.Width,im.Height),ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);int len=im.Width*im.Height*4;if(put==null){put=new byte[len];Marshal.Copy(d.Scan0,put,0,len);}else Marshal.Copy(put,0,d.Scan0,len);im.UnlockBits(d);return put;}
 void Process(){
 if(src==null)return;int k=op.SelectedIndex,v=(int)n.Value,w=src.Width,h=src.Height,m=w*h;byte[] s=Data(src),t=(byte[])s.Clone();int[] g=new int[m];long sum=0,total=0;
 for(int i=0;i<m;i++){int j=i*4;g[i]=(299*s[j+2]+587*s[j+1]+114*s[j]+500)/1000;sum+=g[i];}
 jpg=null;res=new Bitmap(src);string line="";
 if(k==4){using(var stream=new MemoryStream()){var enc=Array.Find(ImageCodecInfo.GetImageEncoders(),x=>x.MimeType=="image/jpeg");var p=new EncoderParameters(1);p.Param[0]=new EncoderParameter(System.Drawing.Imaging.Encoder.Quality,(long)v);src.Save(stream,enc,p);jpg=stream.ToArray();stream.Position=0;using(var im=Image.FromStream(stream))res=new Bitmap(im);line=String.Format("质量 {0}    ·    输出 {1} 字节    ·    文件缩小 {2:F1}%",v,jpg.Length,100-100.0*jpg.Length/new FileInfo(file).Length);}}
 else{
 if(k==2&&v%2==0)throw new Exception("窗口边长应为奇数");
 var z=new byte[v>0&&k==2?v*v:1];
 for(int i=0;i<m;i++){int x=i%w,y=i/w,j=i*4;
 if(k==0){for(int c=0;c<3;c++)t[j+c]=(byte)Math.Min(255,Math.Max(0,s[j+c]+v));total+=(299*t[j+2]+587*t[j+1]+114*t[j]+500)/1000;}
 if(k==1||k==3){bool white=g[i]>=v;if(k==3){white=false;if(x>0&&y>0&&x<w-1&&y<h-1){int dx=g[i-w+1]+2*g[i+1]+g[i+w+1]-g[i-w-1]-2*g[i-1]-g[i+w-1],dy=g[i+w-1]+2*g[i+w]+g[i+w+1]-g[i-w-1]-2*g[i-w]-g[i-w+1];white=dx*dx+dy*dy>=v*v;}}if(white)total++;t[j]=t[j+1]=t[j+2]=(byte)(white?255:0);}
 if(k==2){int r=v/2;if(x>=r&&x<w-r&&y>=r&&y<h-r){for(int c=0;c<3;c++){int u=0;for(int yy=-r;yy<=r;yy++)for(int xx=-r;xx<=r;xx++)z[u++]=s[j+4*(yy*w+xx)+c];Array.Sort(z);t[j+c]=z[z.Length/2];}}if(t[j]==t[j+1]&&t[j]==t[j+2]&&(t[j]==0||t[j]==255))total++;}
 }
 Data(res,t);line=k==0?String.Format("平均灰度    {0:F2}  →  {1:F2}",1.0*sum/m,1.0*total/m):k==2?v+" × "+v+" 窗口    ·    纯黑或纯白像素剩余 "+total+" 个":String.Format("{0}像素    {1} 个    ·    占比 {2:F2}%",k==1?"白色":"边缘",total,100.0*total/m);}
 b.Image=res;stat.Text=op.Text+"    /    "+line;}
 [STAThread]public static void Main(){Application.EnableVisualStyles();Application.Run(new Lab());}
}


