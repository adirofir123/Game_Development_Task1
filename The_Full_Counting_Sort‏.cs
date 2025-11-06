void countSort(vector<vector<string>> arr) {
    int n = arr.size();
    vector<vector<string>> buckets(100);

    for (int i = 0; i < n; ++i) {
        int key = stoi(arr[i][0]);
        string val = arr[i][1];

        if (i < n / 2) {
            buckets[key].push_back("-");
        } else {
            buckets[key].push_back(val);
        }
    }

    for (int i = 0; i < 100; ++i) {
        for (size_t j = 0; j < buckets[i].size(); ++j) {
            cout << buckets[i][j] << " ";
        }
    }
}