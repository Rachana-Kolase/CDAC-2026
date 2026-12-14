package com.cdac;
public class Anagram {
    public static void main(String[] args) {

        String s1 = "listen";
        String s2 = "silent";

        int[] count = new int[256];

        if (s1.length() != s2.length()) {
            System.out.println("Not Anagram");
            return;
        }

        // Count characters in first string
        for (int i = 0; i < s1.length(); i++) {
            count[s1.charAt(i)]++;
        }

        // Decrease characters in second string
        for (int i = 0; i < s2.length(); i++) {
            count[s2.charAt(i)]--;
        }

        // Check character counts
        boolean isAnagram = true;

        for (int i = 0; i < 256; i++) {
            if (count[i] != 0) {
                isAnagram = false;
                break;
            }
        }

        if (isAnagram) {
            System.out.println("Anagram");
        } else {
            System.out.println("Not Anagram");
        }
    }
}




















