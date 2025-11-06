
int getMinimumCost(int k, vector<int> c) {
    sort(c.begin(), c.end(), greater<int>());

    long long total = 0;

    for (int i = 0; i < (int)c.size(); ++i) {
        int multiplier = i / k + 1; 
        total += 1LL * multiplier * c[i];
    }

    return (int)total;
}