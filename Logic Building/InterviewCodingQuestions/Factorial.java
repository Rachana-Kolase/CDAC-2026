package com.cdac;


//Factoraial of 5=5*4*3*2*1=120
class factorial{
public static void main(String args[]){
 int n=5;
 int fact=1;
 for (int i=1;i<=n;i++) {
	 fact=fact*i;
 }
 System.out.println("factorial of 5:" +fact);
}
}