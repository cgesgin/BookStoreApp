
$('#tblData').DataTable({
    ajax: '/product/getall',
    columns: [
        { data: 'title', width: '20%' },
        { data: 'price', width: '15%' ,render: function(data) {
            return '$' + data.toFixed(2);
        }},
        { data: 'isbn', width: '20%' },
        { data: 'author', width: '20%' },
        { data: 'category.name', width: '25%', render: function(data) {
            return '<span class="badge bg-primary">' + data + '</span>';
        }},
        { data: 'id', width: '20%', render: function(data) {
            return `<div class="d-flex gap-2 justify-content-end">
                            <a href="/Customer/Product/CreateAndUpdate?id=${data}" class="btn btn-sm btn-outline-success">
                                 <i class="bi bi-pencil-square"></i> Edit
                            </a>
                              <a onclick="Delete('/Customer/Product/Delete/${data}')" class="btn btn-sm btn-outline-danger">
                                 <i class="bi bi-trash"></i> Delete
                            </a>
                        </div > `;
        }},
        {defaultContent: '' , width: '20%' }
    ],
});