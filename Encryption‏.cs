string encryption(string s) {
    string t;
    for(char ch : s) {
        if(ch != ' ')
            t += ch;
    }

    int L = t.size();
    double root = sqrt(L);
    int rows = floor(root);
    int cols = ceil(root);

    if (rows * cols < L)  
        rows++;

    string result;

    for (int c = 0; c < cols; ++c) {
        for (int r = 0; r < rows; ++r) {
            int idx = r * cols + c;
            if (idx < L)
                result += t[idx];
        }
        if (c != cols - 1)
            result += ' ';
    }

    return result;
}