int surfaceArea(vector<vector<int>> A) {
    int H = A.size();
    int W = A[0].size();
    int area = 0;

    for (int i = 0; i < H; ++i) {
        for (int j = 0; j < W; ++j) {
            int h = A[i][j];
            if (h == 0) continue;

            area += 2;

            int north = (i == 0) ? 0 : A[i - 1][j];
            area += max(0, h - north);

            int south = (i == H - 1) ? 0 : A[i + 1][j];
            area += max(0, h - south);

            int west = (j == 0) ? 0 : A[i][j - 1];
            area += max(0, h - west);

            int east = (j == W - 1) ? 0 : A[i][j + 1];
            area += max(0, h - east);
        }
    }

    return area;
}