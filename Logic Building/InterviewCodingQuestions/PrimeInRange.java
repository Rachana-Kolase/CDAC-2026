package com.cdac;

public class PrimeInRange {
    public static void main(String[] args) {

        int start = 10, end = 30;

        for (int num = start; num <= end; num++) {
            int count = 0;

            for (int i = 1; i <= num; i++) {
                if (num % i == 0) {
                    count++;
                }
            }

            if (count == 2) {
                System.out.print(num + " ");
            }
        }
    }
}

