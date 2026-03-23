// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('alpine:init', () => {
    //const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    const csrfToken = document.querySelector('meta[name="csrf-token"]').content;

    Alpine.data('todoApp', () => ({
        todos: [],
        newTitle: '',
        //token: csrfToken,

        async load() {
            console.log(csrfToken);
            const res = await fetch('/Todos/List');
            this.todos = await res.json();
        },

        async add() {
            if (!this.newTitle.trim()) return;

            const res = await fetch('/Todos/Add', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    //'RequestVerificationToken': csrfToken
                },
                body: JSON.stringify({ title: this.newTitle })
            });

            if (!res.ok) {
                console.error(await res.json());
                return;
            }

            const todo = await res.json();
            this.todos.push(todo);
            this.newTitle = '';
        },

        async remove(id) {
            await fetch('/Todos/Delete', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': csrfToken
                },
                body: JSON.stringify(id)
            });

            this.todos = this.todos.filter(t => t.id !== id);
        }
    }));

    Alpine.data('counter', () => ({
        count: 0,

        increment() {
            this.count++;
        },

        decrement() {
            this.count--;
        },
    }));
})

