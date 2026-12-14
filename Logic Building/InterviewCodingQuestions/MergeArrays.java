package com.cdac;
class MergeArrays
{
    public static void main(String[] args)
    {
        int arr1[] = {10, 20, 30};
        int arr2[] = {40, 50, 60};
//Sizes
        int n1 = arr1.length;
        int n2 = arr2.length;

        int arr3[] = new int[n1 + n2];

        for(int i = 0; i < n1; i++)
        {
            arr3[i] = arr1[i];
        }

        for(int i = 0; i < n2; i++)
        {
            arr3[n1 + i] = arr2[i];
        }

        System.out.print("Merged Array: ");

        for(int i = 0; i < arr3.length; i++)
        {
            System.out.print(arr3[i] + " ");
        }
    }
}
