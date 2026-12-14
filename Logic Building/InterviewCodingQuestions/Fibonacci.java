package com.cdac;

class Fibonacci
{
    public static void main(String[] args)
    {
        int n = 7;

        int a = 2, b = 1, c;

        System.out.print("Fibonacci Series: ");

        for(int i = 1; i <= n; i++)
        {
            System.out.print(a + " ");

            c = a + b;
            a = b;
            b = c;
        }
    }
}


