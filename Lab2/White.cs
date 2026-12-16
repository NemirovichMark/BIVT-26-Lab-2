namespace Lab2
{
    public class White
    {
        const double E = 0.0001;
        public int Task1(int n)
        {
            int answer = 0;
            for (int i = 1; i <= n; i++)
                answer += 3 * i - 1;
            return answer;
        }
        public double Task2(int n)
        {
            double answer = 0;
            for (int i = 1; i <= n; i++)
                answer += 1.0 / i;
            return answer;
        }
        public long Task3(int n)
        {
            long answer = 1;
            for (int i = 2; i <= n; i++)
                answer *= i;
            return answer;
        }
        public long Task4(int a, int b)
        {
            long answer = 1;
            for (int i = 0; i < b; i++)
                answer *= a;
            return answer;
        }
        
        public int Task5(int L)
        {
            int answer = 0;

            // code here
            int p = 1;
            int n = 1;
            while (p <= L)
            {
                p *= n;
                if (p > L)
                    break;
                n += 3;
            }
            answer = n;
            // end

            return answer;
        }
        public double Task6(double x)
        {
            double answer = 1;
            double term = x * x;
            while (term >= E)
            {
                answer += term;
                term *= x * x;
            }
            return answer;
        }

        public int Task7(int n)
        {
            int answer = 0;
            int sum = 0;
            while (sum < n)
            {
                answer++;
                sum += answer;
            }
            return answer;
        }
        public int Task8(double L, double v)
        {
            int answer = 0;
            const double R = 6371.0;
            double h = Math.Sqrt(R * R + L * L) - R;
            double t = h / v;
            answer = (int)Math.Ceiling(t);
            return answer;
        }
    }
}
