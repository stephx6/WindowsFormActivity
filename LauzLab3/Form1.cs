namespace LauzLab3;

public partial class Form1 : Form {
    public Form1() {
        InitializeComponent();
    }
    
    private void button1_Click_1(object sender, EventArgs e) {

        String name = username_input.Text;
        username_placeholder.Text = $"Hello {name}";
    }

    private void checkPassword_Click(object sender, EventArgs e) {
        String password = "12345";
        String userInputPassword = userPassword.Text;
        if (userInputPassword == password) {
            password_res.Text = "Access Granted";
        }
        else {
            password_res.Text = "Access Denied";
        }
    }
    
    //ACTIVITY 2 
    private void add_Click(object sender, EventArgs e) {
        int firstNumber = Convert.ToInt32(firstNum.Text);
        int secondNumber = Convert.ToInt32(secondNum.Text);
        int total = firstNumber + secondNumber;
        result.Text = $"Answer: {total}";
    }

    private void button3_Click(object sender, EventArgs e) {
        int firstNumber = Convert.ToInt32(firstNum.Text);
        int secondNumber = Convert.ToInt32(secondNum.Text);
        int total = firstNumber - secondNumber;
        result.Text = $"Answer: {total}";
    }

    private void button4_Click(object sender, EventArgs e) {
        int firstNumber = Convert.ToInt32(firstNum.Text);
        int secondNumber = Convert.ToInt32(secondNum.Text);
        int total = firstNumber * secondNumber;
        result.Text = $"Answer: {total}";
    }

    private void button5_Click(object sender, EventArgs e) {
        int firstNumber = Convert.ToInt32(firstNum.Text);
        int secondNumber = Convert.ToInt32(secondNum.Text);
        int total = firstNumber / secondNumber;
        result.Text = $"Answer: {total}";
    }


}