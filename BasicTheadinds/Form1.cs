namespace BasicTheadinds
{
    public partial class FrmBasicThread : Form
    {
        public FrmBasicThread()
        {
            InitializeComponent();
        }

        private void FrmBasicThread_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "- Thread Starts -";

           
            Thread threadA = new Thread(MyThreadClass.Thread1);
            Thread threadB = new Thread(MyThreadClass.Thread1);
            Thread threadC = new Thread(MyThreadClass.Thread1);
            Thread threadD = new Thread(MyThreadClass.Thread1);

         
            threadA.Name = "Thread A";
            threadB.Name = "Thread B";
            threadC.Name = "Thread C";
            threadD.Name = "Thread D";

        
            threadA.Priority = ThreadPriority.Highest;
            threadB.Priority = ThreadPriority.Normal;
            threadC.Priority = ThreadPriority.AboveNormal;
            threadD.Priority = ThreadPriority.BelowNormal;

           
            threadA.Start();
            threadB.Start();
            threadC.Start();
            threadD.Start();

         
            threadA.Join();
            threadB.Join();
            threadC.Join();
            threadD.Join();

            
            Console.WriteLine("- End of Thread -");
            lblStatus.Text = "- End of Thread -";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
           

        }
    }
}
