public static class Arrays
{
    /// <summary>
    /// This function will produce an array of size 'length' starting with 'number' followed by multiples of 'number'.  For 
    /// example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  Assume that length is a positive
    /// integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>

    public static double[] MultiplesOf(double number, int length)
    {

        // create a new array that is a doulbe with the length of that array set to the length that is pased in. This will allow it to be created with the
        // length being dynamic to an extent.
        // We will need to itterate over each miltiples of with the number being passed. The itterator should be less than the length.
        // We should use a for loop with the itterator for each index of the array we want to set the itterator to the number times the iiterator plus 1.
        // If we do this we should get each index set correctly and return the total result
        
        double[] result = new double[length];
        for (int i = 0; i < length; i++)
        {
            result[i] = number * (i + 1);
        }


        return result; // replace this return statement with your own
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  For example, if the data is 
    /// List<int>{1, 2, 3, 4, 5, 6, 7, 8, 9} and an amount is 3 then the list after the function runs should be 
    /// List<int>{7, 8, 9, 1, 2, 3, 4, 5, 6}.  The value of amount will be in the range of 1 to data.Count, inclusive.
    ///
    /// Because a list is dynamic, this function will modify the existing data list rather than returning a new list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        // first we need to get the count of the list that is passed in the function.
        // second we will use the getRange function\method from the List system class. the first argument take the count minus the ammount
        // we want to shift the data by. The secound argument is the index or entry in the array we will shift.
        // we then use the RemoveRange function\Method of the List system class. to remove the number of elements with the same paramteres used in the getRange method
        // We then set the index at the start with 0 index and then take the range variable we calculated earlier which is a sub array from the main array.
        // then use the InsertRange to insert or off-set the list so the data is shifted or rotated by the amount desired.

        int n = data.Count;

        List<int> range = data.GetRange(n - amount, amount);
        data.RemoveRange(n - amount, amount);
        data.InsertRange(0, range);
    }
}
