/*
 * 지뢰 찾기 프로그램
 * 
 * 
 */
namespace Mineswepper
{
    internal class Minesweeper
    {
        static int[,] direction = new int[8, 2] { { -1, -1 }, { -1, 0 }, { -1, 1 }, { 0, -1 }, { 0, 1 }, { 1, -1 }, { 1, 0 }, { 1, 1 } }; // 8방향 탐색 배열
        static int Menu() // 메뉴 기능
        {
            string system_message = "";
            string input;
            do
            {
                Console.Clear();
                Console.WriteLine("===================");
                Console.WriteLine("===================");
                Console.WriteLine("[지뢰찾기 게임]    ");
                Console.WriteLine("1. 게임 플레이     ");
                Console.WriteLine("2. How to Play     ");
                Console.WriteLine("3. Credits         ");
                Console.WriteLine("4. 프로그램 종료   ");
                Console.WriteLine("===================");
                Console.WriteLine("===================");
                Console.Write(system_message);
                Console.Write("원하는 숫자를 입력하세요 : ");
                input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 4) // TryParse는 변환 실패시 false를 반환.
                {
                    return choice;
                }
                system_message = "올바른 숫자를 입력해주시길 바랍니다.\n";

            } while (true);

            return 0; // 현 Logic 상 절대 도달 할 수 없음.
        }
        static Boolean IndexSafeCheck(int cursorX, int cursorY, int boardSize) // 인덱스 범위를 넘어가는지 확인
        {
            if (cursorX < 0 || cursorX >= boardSize)
            {
                return false;
            }
            if (cursorY < 0 || cursorY >= boardSize)
            {
                return false;
            }
            return true;
        }


        static void InItBoard(int[,] gameBoard) // 보드 초기화
        {
            int n = gameBoard.GetLength(0); // 보드판이 n * n 형태
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    gameBoard[i, j] = -2;
                }
            }
        }

        static void dfs(int[,] realBoard, int[,] gameBoard, int cursorX, int cursorY) // 지뢰 찾기에서 빈칸일때 하나하나 들어가서 탐색
        {
            int n = realBoard.GetLength(0);
            gameBoard[cursorX, cursorY] = realBoard[cursorX, cursorY];
            for (int k = 0; k < 8; k++)
            {
                int x = cursorX + direction[k, 0];
                int y = cursorY + direction[k, 1];

                if (IndexSafeCheck(x, y, n) == true)
                {
                    if (realBoard[x, y] == -1 && gameBoard[x, y] == -2) // 지뢰 무시
                    {
                        continue;
                    }
                    else if (realBoard[x, y] >= 0 && gameBoard[x, y] == -2) // 방문한 적이 없는 부분 확인.
                    {
                        gameBoard[x, y] = realBoard[x, y];
                        if (realBoard[x, y] == 0) // 만약 그곳도 빈칸이면 더 깊숙히 탐색 들어감.
                        {
                            dfs(realBoard, gameBoard, x, y);
                        }
                    }
                }
            }
        }

        static Boolean OpenBoard(int[,] realBoard, int[,] gameBoard, int cursorX, int cursorY) // 칸 열기
        {
            int target = realBoard[cursorX, cursorY]; // 해당 칸 확인

            if (target >= 1 && target <= 8) // 8방향 내 지뢰 개수가 적힌 숫자면 해당 칸만 오픈
            {
                gameBoard[cursorX, cursorY] = realBoard[cursorX, cursorY];
            }
            else if (target == 0) // 빈칸이면, 주변 빈칸 및 숫자 개수 모두 탐색(8방향 내)
            {
                dfs(realBoard, gameBoard, cursorX, cursorY);
            }
            else if (target == -1) // 지뢰인 경우 게임 끝
            {
                return true;
            }
            return false;
        }
        static Boolean WinCheck(int[,] realBoard, int[,] gameBoard) // 승리 여부 확인
        {
            int n = gameBoard.GetLength(0); // 보드판이 n * n 형태 보장.
            int none_mine_cnt = 0;
            int safe_cnt = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (realBoard[i, j] != -1) // 실제 보드에서 지뢰가 아닌 개수를 확인
                    {
                        none_mine_cnt++;
                    }
                    if (gameBoard[i, j] >= 0) // 게임 보드에서 열람된 애들 중 안전한 애들 확인.
                    {
                        safe_cnt++;
                    }
                }
            }

            if (none_mine_cnt == safe_cnt) // 지뢰가 아닌 곳의 개수와 열린 갯수가 같으면 승리
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static void MineBoardSetting(int[,] realBoard, int mineCount, int cursorX, int cursorY) // 지뢰 찾기 게임판 셋팅
        {

            Random rand = new Random(); // 랜덤 값 생성 (지뢰가 배정될 위치)
            int mine_number;
            int n = realBoard.GetLength(0); // 보드판이 n * n 형태
            for (int i = 1; i <= mineCount; i++)
            {
                bool mineSet = false;
                while (mineSet == false)
                {
                    mine_number = rand.Next(n * n);
                    if (realBoard[mine_number / n, mine_number % n] == 0 && !((cursorX == mine_number / n) && (cursorY == mine_number % n)))
                    {
                        realBoard[mine_number / n, mine_number % n] = -1; // 지뢰
                        mineSet = true;
                    }
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    int cnt = 0;
                    if (realBoard[i, j] == -1) continue; // 지뢰인 곳은 보드판 갱신하지 못하게 막음.
                    for (int k = 0; k < 8; k++)
                    {
                        int x = i + direction[k, 0];
                        int y = j + direction[k, 1];

                        if (IndexSafeCheck(x, y, n) == true)
                        {
                            if (realBoard[x, y] == -1)
                            {
                                cnt++;
                            }
                        }
                    }
                    realBoard[i, j] = cnt; // 8방향 내 지뢰 개수 정보 업데이트
                }
            }

        }
        static void PrintBoard(int[,] realBoard, int[,] gameBoard, int cursorX, int cursorY) // 보드 출력
        {
            int n = gameBoard.GetLength(0); // 보드판이 n * n 형태

            Console.Clear();
            Console.WriteLine("[지뢰찾기 판]");
            Console.WriteLine("==========================");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (cursorX == i && cursorY == j) // 현재 커서 위치 출력
                    {
                        Console.Write("▣");
                    }
                    else if (gameBoard[i, j] == -2) // 열람하지 않은 경우
                    {
                        Console.Write("■");
                    }
                    else if (gameBoard[i, j] >= 1 && gameBoard[i, j] <= 8) // 지뢰 개수 오픈된 경우
                    {
                        Console.Write($"{gameBoard[i, j]} ");
                    }
                    else if (gameBoard[i, j] == 0) // 빈칸
                    {
                        Console.Write("□");
                    }
                    else if (gameBoard[i, j] == -3) // 깃발 세운 경우
                    {
                        Console.Write($"{"F"} ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("==========================");
            Console.WriteLine("단축키 도움말 버튼 : H");
        }
        static void DebugBoard(int[,] realBoard, int n)  // 인게임 내 저장되는
        {
            Console.WriteLine("======[Debug Board]=======");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{realBoard[i, j],2}");
                }
                Console.WriteLine();
            }
            Console.WriteLine("======[Debug Board]=======");
        }

        static void Help() // 단축키 출력 함수
        {
            Console.Clear();
            Console.WriteLine("============================");
            Console.WriteLine("[단축키]");
            Console.WriteLine("↑ ↓ ← → : 커서 이동 ");
            Console.WriteLine("Space : 칸 열기 ");
            Console.WriteLine("F : 깃발 설치 / 해제");
            Console.WriteLine("Q : 게임 종료");
            Console.WriteLine("============================");
            Console.WriteLine("게임 화면으로 돌아가려면 아무키나 입력하세요");
            Console.ReadKey();
        }
        static void PlayGame()
        {
            int[,] gameBoard = new int[9, 9];
            int[,] realBoard = new int[9, 9];
            int board_size = gameBoard.GetLength(0); // 지뢰찾기의 보드 판은 n*n 형태.
            int mineCount = 10;
            int cursorX = 0;
            int cursorY = 0;

            string system_message = "";

            Boolean first_open = true;
            ConsoleKeyInfo input_key;

            InItBoard(gameBoard);
            while (true)
            {
                PrintBoard(realBoard, gameBoard, cursorX, cursorY);
                // DebugBoard(realBoard, board_size); 지뢰 찾기를 잘 못하여 답 출력 해놓고 테스트...


                Console.Write(system_message);
                input_key = Console.ReadKey(true);

                if (input_key.Key == ConsoleKey.UpArrow) // 위쪽 화살표
                {
                    cursorX--;
                    if (IndexSafeCheck(cursorX, cursorY, board_size) == false) cursorX++; // 초과 범위 처리
                }
                else if (input_key.Key == ConsoleKey.DownArrow) // 아래쪽 화살표
                {
                    cursorX++;
                    if (IndexSafeCheck(cursorX, cursorY, board_size) == false) cursorX--; // 초과 범위 처리
                }
                else if (input_key.Key == ConsoleKey.LeftArrow) // 왼쪽 화살표
                {
                    cursorY--;
                    if (IndexSafeCheck(cursorX, cursorY, board_size) == false) cursorY++; // 초과 범위 처리
                }
                else if (input_key.Key == ConsoleKey.RightArrow) // 오른쪽 화살표
                {
                    cursorY++;
                    if (IndexSafeCheck(cursorX, cursorY, board_size) == false) cursorY--; // 초과 범위 처리
                }
                else if (input_key.Key == ConsoleKey.Spacebar) // 칸 열기
                {
                    if (first_open == true) // 사용자가 첫번째로 칸을 열었을때는 지뢰가 아님을 보장.
                    {
                        MineBoardSetting(realBoard, mineCount, cursorX, cursorY);
                        first_open = false;
                    }

                    if (gameBoard[cursorX, cursorY] == -2) // 열람 된 적이 없어야 함.
                    {
                        if (OpenBoard(realBoard, gameBoard, cursorX, cursorY) == true)
                        {
                            Console.WriteLine("사용자가 지뢰를 클릭하였습니다.");
                            Console.WriteLine("메뉴로 돌아가려면 아무키나 입력하세요");
                            Console.ReadKey();
                            break;
                        }

                        if (WinCheck(realBoard, gameBoard) == true) // 승리 체크했을때 이긴 경우 게임 종료.
                        {
                            Console.WriteLine("축하합니다. 승리하셨습니다.");
                            Console.WriteLine("메뉴로 돌아가려면 아무키나 입력하세요");
                            Console.ReadKey();
                            break;
                        }
                    }
                    else
                    {
                        system_message = "이미 열람된 칸을 다시 열 수 없습니다.";
                        continue;
                    }
                }
                else if (input_key.Key == ConsoleKey.F) // 깃발 세우기
                {
                    if (gameBoard[cursorX, cursorY] == -2) // 열람 된 적이 없어야 함.
                    {
                        gameBoard[cursorX, cursorY] = -3; // 깃발
                    }
                    else if (gameBoard[cursorX, cursorY] == -3)
                    {
                        gameBoard[cursorX, cursorY] = -2;
                    }
                    else
                    {
                        system_message = "이미 열람된 곳에는 깃발을 세울 수 없습니다.";
                        continue;
                    }
                }
                else if (input_key.Key == ConsoleKey.Q) // 게임 종료
                {
                    Console.WriteLine("사용자가 게임을 종료하였습니다.");
                    Console.WriteLine("메뉴로 돌아가려면 아무키나 입력하세요");
                    Console.ReadKey();
                    break;
                }
                else if (input_key.Key == ConsoleKey.H) // 도움말
                {
                    Help();
                }
                system_message = "";
            }
        }

        static void HowToPlay() // 게임 방법 설명
        {
            Console.Clear(); // 화면 지우기
            Console.WriteLine("[규칙 설명]");
            Console.WriteLine("게임 판에는 무작위하게 지뢰가 깔려있습니다.");
            Console.WriteLine("지뢰가 없는 칸을 열면 숫자가 써져 있는데, 이 숫자는 이웃한 칸에 있는 지뢰의 개수를 뜻 합니다.");
            Console.WriteLine("이 숫자로 지뢰가 있는 칸과 없는 칸을 구별하고, 지뢰가 있을 것이라 예상되는 칸에 깃발을 세워 표시할 수 있습니다.");
            Console.WriteLine("===========================================");
            Console.WriteLine("[단축키]");
            Console.WriteLine("↑ ↓ ← → : 커서 이동 ");
            Console.WriteLine("Space : 칸 열기 ");
            Console.WriteLine("F : 깃발 설치 / 해제");
            Console.WriteLine("Q : 게임 종료");
            Console.WriteLine("===========================================");
            Console.WriteLine("===========================================");
            Console.WriteLine("[각 칸의 의미]");
            Console.WriteLine("■ : 닫힌 칸");
            Console.WriteLine("F : 깃발 표기");
            Console.WriteLine("* : 지뢰");
            Console.WriteLine("0~8 : 열린 칸 주변의 지뢰 수");
            Console.WriteLine("□ : 주변 지뢰가 0인 열린 칸");
            Console.WriteLine("===========================================");
            Console.WriteLine("계속 하려면 아무키나 입력하세요");
            ConsoleKeyInfo key = Console.ReadKey(true);
        }

        static void Credits()
        {
            Console.Clear(); // 화면 지우기
            Console.WriteLine("Made By. FanJae.");
            Console.WriteLine("여기에 무엇이 들어가면 좋을까요..");
            Console.WriteLine("계속 하려면 아무키나 입력하세요");
            ConsoleKeyInfo key = Console.ReadKey(true);

        }

        static void Main(string[] args)
        {
            int input;
            while (true)
            {
                input = Menu();
                switch (input)
                {
                    case 1:
                        PlayGame();
                        break;

                    case 2:
                        HowToPlay();
                        break;

                    case 3:
                        Credits();
                        break;
                    case 4:
                        Console.WriteLine("프로그램을 종료합니다.");
                        return;
                    default:
                        Console.WriteLine("[Error] : Logical Error");  // 절대 도달할 수 없음.(정상적인 루트라면)
                        break;
                }
            }
        }
    }
}
