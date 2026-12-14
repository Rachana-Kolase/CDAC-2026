package com.cdac;

public class Calculator {
    public static void main(String[] args) {

        int a = 10, b = 5;
        char op;

        System.out.println("Enter operator (+, -, *, /): ");
        op = '+';

        switch (op) {
            case '+':
                System.out.println("Result = " + (a + b));
                break;

            case '-':
                System.out.println("Result = " + (a - b));
                break;

            case '*':
                System.out.println("Result = " + (a * b));
                break;

            case '/':
                System.out.println("Result = " + (a / b));
                break;
        }
    }
}

