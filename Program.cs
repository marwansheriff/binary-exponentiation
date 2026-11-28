
static long Largepower(long x, long y,int mod) //call = c 
{
    x=x % mod;
    if (y == 0) //f1
    {
        return 1;
    }
    else if (y == 1) //f2
    {
        return (x % mod);
    }
   else if (y % 2 == 1){ //f3 
    return  x * Largepower(x,y-1,mod) % mod ; 
    }
    else if(y% 2 == 0) //f4
    {
        return Largepower((x*x)%mod,y/2,mod) %mod; 
    }
   return 1; 

   /*
   tracing the code for 2^9 mod 133
   c 2,9 > f2 2 * c 2,8 > f4 c 4,4 > f4 c 16, 2 > f4 c 256%133,1 > 123
         (2*123 = 246)%133 =113      <  123    < 123   <   123   <  123  <
   */
}
while (true){
long x = Convert.ToInt64(Console.ReadLine());
long y = Convert.ToInt64(Console.ReadLine());

var result = Largepower(x, y,133);
Console.WriteLine(result);
}


/*
pseudo code
take example of 64^65 mod 133
check if power is even
 if even {
 
return (64*64 mode ) ^ split the power in half    
 => return largenumbermod(x*x mod ,y/2)
 }
 if odd {

 return x mod 133 * x^power-1
 
 => return x mod 133 * largenumbermod(x,y-1) mod
 }


base case y == 1
{
return x mod 133 
}

other cases y == 0
{
return 1
}


*/