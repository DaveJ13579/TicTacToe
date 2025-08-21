// Change History
// Date         Developer       Change
//2025-02-11    Group16          Began building application. Added event handler for "End Game" button.
//2025-02-13    Group16          Added event handler for when any  gameboard button on the gameboard is clicked. (human turn)
//2025-02-14    Group16          Further refined the gameboard button event handler. Made a 2d array of the gameboard
//                                  buttons so that the computer will be able to randomly pick one. Added event handler for reset
//2025-02-15    Group16          Wrote code so that the computer will randomly generate a row and column out of the gameboard 
//                                  array to make its move. Wrote logic for finding a winner and a tie. Testing and debugging.
//2025-02-16    Group16          Added code to tally and display the scores. Added code for player to enter their name and have it 
//                                  added to a welcome message and displayed on the scoreboard. Scoreboard is hidden until name is 
//                                     entered and "submit" button is pressed. 

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// Tic Tac Toe game where a human player plays against the computer.
// Standard tic tac toe rules apply - 3 in a row wins, 1 move at a time.
// Player to go first is randomly chosen and assigned "x", other player assigned "o"
// Computer randomly chooses box to fill. any empty box is good, no "thinking" needed.
// Winner or tie is announced in label display.

namespace Cs1tic
{
    public partial class Form1 : Form
    {
        // Global variables for gameplay
        private bool isGameOver = false;
        private bool isHumanX = false;
        private Button[,] gameBoard;        
        private int moveCounter = 0;
        private string curPlayer = "";
        private string playerName = "";
        private int numPlayerWins = 0;
        private int numCompWins = 0;
        private int numTies = 0;

        // Launches the game
        public Form1()
        {
            InitializeComponent();           
            InitializeGetName();
           
        }

        // Starts the game by asking for the players name. Scoreboard, reset game button, and exit button are hidden
        private void InitializeGetName()
        {
            //Show necessary operations for entering name. 
            submitNameBtn.Visible = true;
            playerNameTxt.Visible = true;
            display.Text = "Enter your name. Click submit.";

            //Hide the other score information
            playerLbl.Visible = false;
            compLbl.Visible = false;
            tieLbl.Visible = false;
            resetBtn.Visible = false;
            terminateBtn.Visible = false;
            playerWinLbl.Visible = false;
            compWinLbl.Visible = false;
            tieScoreLbl.Visible = false;
        }

        // Method to set up the gameboard, set all button text to "", reset isGameOver, move counter
        // and label display, and decide who has the first move.
        // Display the scoreboard that was hidden in the InitializeGetName method. 
        private void InitializeGame()
        {
            //Show all score information again
            playerLbl.Visible = true;
            compLbl.Visible = true;
            tieLbl.Visible = true;
            resetBtn.Visible = true;
            terminateBtn.Visible = true;
            playerWinLbl.Visible = true;
            compWinLbl.Visible = true;
            tieScoreLbl.Visible = true;

            //Reset game and update the score tracker
            isGameOver = false;
            moveCounter = 0;
            playerLbl.Text = $"{playerName}:";                       
            playerWinLbl.Text = numPlayerWins.ToString();
            compWinLbl.Text = numCompWins.ToString();
            tieScoreLbl.Text = numTies.ToString();



            
            //Build a gamebord with the buttons that make up the grid
            gameBoard = new Button[3, 3]
            {
                {upLeftBtn, upCentBtn, upRightBtn},
                {midLeftBtn, midCentBtn, midRightBtn},
                {lowLeftBtn, lowCentBtn, lowRightBtn},
            };

            

            //Set each buttons text to "" and enable buttons to start the game.
            foreach (Button button in gameBoard) 
            {
                button.Text = "";
                button.Enabled = true;
            }            
             
            // Determine who goes first and is assigned "x"
            isHumanX = new Random().Next(2) == 0;

            // If the human is not "x", the computer has first turn. Control is passed to 
            // computerTurn method.
            if (!isHumanX)
            {
                computerTurn();
            }
            
        }

        // Determine if the computer is using "x" or "o" each round. Generate a random row and column
        // in the 2d gameBoard array to select. If the box is already taken, pick another until an empty 
        // box is found. 
        private void computerTurn()
        {
            //Update curPlayer to " the computer"
            curPlayer = "Computer";

            // Check if game is still being played - no winner, no tie
            if (isGameOver) return;

            // Set button text for human player to "x" or "o" based off isHumanX boolean
            string btnText = "";
            if (isHumanX)
            {
                btnText = "O";
            }
            else
            {
                btnText = "X";
            }

            // Genertate random gameBoard index for computer to pick
            int row = new Random().Next(3);
            int col = new Random().Next(3);

            //Ensure that the box has not already been selected. If not, assign correct button text.
            while (gameBoard[row, col].Text != "")
            {
                row = new Random().Next(3);
                col = new Random().Next(3);
            }
            gameBoard[row, col].Text += btnText;
            
            
            // add 1 to the move counter.
            moveCounter++;

            // First, check to see if there was a winner, then check for a tie.
            checkForWin();
            checkForTie();
        }


        // Human player selects a box. If the box is empty, the correct marking "x' or "o" is placed in it.        
        private void GameBoardBtn_Click(object sender, EventArgs e)
        {
            // Update curPlayer to playerName
            curPlayer = playerName;

            //Clear disply text for smoother look
            display.Text = "";

            // Check if game is still being played - no winner, no tie
            if (isGameOver) return;


            // Checks if button has already been selected and then adds appropriate text
            Button button = (Button)sender;
            if (button.Text == "")
            {
                // Set button text for human player to "x" or "o" based off isHumanX boolean
                string btnText = "";
                if (isHumanX)
                {
                    btnText = "X";
                }
                else
                {
                    btnText = "O";
                }
                button.Text = btnText;

            }            

            
            // Adds 1 to the move counter
            moveCounter++;

            // Check if the human player won, then check for a tie.
            checkForWin();
            checkForTie();

            // swaps to computer move after player selects button as long as game is still on.
            if (!isGameOver)
            {
                computerTurn();
            }
        }

        // Look at all possible win patterns after each move to determine if there is a winner
        private void checkForWin()
        {
            // Checks each row to see if all three have the same text and aren't ""
            for (int row = 0; row < 3; row++) 
            {
                if (gameBoard[row,0].Text != "" &&
                    gameBoard[row,0].Text == gameBoard[row,1].Text &&
                    gameBoard[row,0].Text == gameBoard[row,2].Text)
                {
                    // pass the winning "x" or "o" to the winner announcement
                    announceWinner(curPlayer);
                    tallyWinner(curPlayer);
                    return;
                }
            }

            // Check each column to see if all three have same text and not ""
            for (int col = 0; col < 3; col++) 
            {
                if (gameBoard[0,col].Text != "" &&
                    gameBoard[0,col].Text == gameBoard[1,col].Text &&
                    gameBoard[0,col].Text == gameBoard[2,col].Text)
                {
                    // pass the winning "x" or "o" to the winner announcement
                    announceWinner(curPlayer);
                    tallyWinner(curPlayer);
                    return;
                }
            }

            // Check for diag win from upper left corner
            if (gameBoard[0,0].Text != "" &&
                gameBoard[0,0].Text == gameBoard[1,1].Text &&
                gameBoard[0,0].Text == gameBoard[2,2].Text)
            {
                // pass the winning "x" or "o" to the winner announcement
                announceWinner(curPlayer);
                tallyWinner(curPlayer);
                return;
            }

            // Check for diag win from upper right corner
            if (gameBoard[0,2].Text != "" &&
                gameBoard[0,2].Text == gameBoard[1,1].Text &&
                gameBoard[0,2].Text == gameBoard[2,0].Text)
            {
                // pass the winning "x" or "o" to the winner announcement
                announceWinner(curPlayer);
                tallyWinner(curPlayer);
                return;
            }
        }        

        // Use the move counter to determine if there was a tie.        
        private void checkForTie()
        {   // If 9  moves and no winner, its a tie. end game and announce
            if (moveCounter == 9 && !isGameOver)
            {
                isGameOver = true;
                display.Text = "Tie Game!";
                numTies += 1;

                foreach (Button button in gameBoard)
                {
                    button.Enabled = false;
                }
            }

        }
        
        // When a winner is determined, announce the winner on the label. 
        private void announceWinner(string winner)
        {
            display.Text = $"{winner} wins the game!";
            isGameOver = true;

            foreach (Button button in gameBoard)
            {
                button.Enabled = false;
            }
        }
        //Check who turn it was when the game was won, add 1 to their score tracker.
        private void tallyWinner(string curPlayer)
        {
            if (curPlayer == "Computer")
            {
                numCompWins += 1;
            }
            else
            {
                numPlayerWins += 1;
            }
        }

        // Exits the application when "End Game" button is clicked
        private void terminateBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Reinitialize the game to reset the gameboard. 
        private void resetBtn_Click(object sender, EventArgs e)
        {
            InitializeGame();
        }

        // When playe enters their name and clicks submit, get rid of submit button and textbox,
        // set their entry to variable playerName and display a welcome message. 
        private void submitNameBtn_Click(object sender, EventArgs e)
        {
            //playerNameTxt.Enabled = false;
            playerNameTxt.BackColor = Color.Thistle;            
            submitNameBtn.Visible = false;
            playerName = playerNameTxt.Text;            
            playerNameTxt.Text = "Scoreboard:";
            display.Text = $"Welcome {playerName}!";
            InitializeGame();

        }
    }
}
